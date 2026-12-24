import { useEffect, useRef, useState } from 'react';
import { ConnectionState, Room, RoomEvent } from 'livekit-client';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import type { LiveKitAdmission } from '@/lib/liveKitIntegrationService';

type ConnectionStatus = 'connecting' | 'connected' | 'reconnecting' | 'disconnected' | 'error';

interface LiveKitRoomPanelProps {
  admission: LiveKitAdmission;
  expectedIdentity: string;
  onLeave: () => void;
}

export default function LiveKitRoomPanel({
  admission,
  expectedIdentity,
  onLeave
}: LiveKitRoomPanelProps) {
  const roomRef = useRef<Room | null>(null);
  const mediaContainerRef = useRef<HTMLDivElement | null>(null);
  const [connectionStatus, setConnectionStatus] = useState<ConnectionStatus>('connecting');
  const [connectionError, setConnectionError] = useState<string | null>(null);
  const [participants, setParticipants] = useState<string[]>([]);
  const [canPublish, setCanPublish] = useState(false);
  const [microphoneEnabled, setMicrophoneEnabled] = useState(false);
  const [cameraEnabled, setCameraEnabled] = useState(false);

  useEffect(() => {
    let disposed = false;
    const room = new Room({ adaptiveStream: true, dynacast: true });
    roomRef.current = room;

    const refreshParticipants = () => {
      setParticipants([
        room.localParticipant.identity,
        ...Array.from(room.remoteParticipants.values()).map(participant => participant.identity)
      ]);
    };
    const detachTrack = (track: { detach: () => HTMLMediaElement[] }) => {
      track.detach().forEach(element => element.remove());
    };
    const failConnection = (message: string) => {
      if (!disposed) {
        setConnectionError(message);
        setConnectionStatus('error');
      }
      void room.disconnect();
    };
    const verifyConnectedParticipant = () => {
      if (room.localParticipant.identity !== expectedIdentity) {
        failConnection('LiveKit connected with an identity that does not match the authenticated account.');
        return;
      }

      const serverCanPublish = room.localParticipant.permissions?.canPublish;
      const serverCanSubscribe = room.localParticipant.permissions?.canSubscribe;
      if (serverCanSubscribe !== true ||
          (admission.role === 'learner' && serverCanPublish !== false) ||
          (admission.role === 'tutor' && serverCanPublish !== true)) {
        failConnection('LiveKit participant permissions do not match the authorized classroom role.');
        return;
      }

      setCanPublish(serverCanPublish === true);
      setConnectionStatus('connected');
      setConnectionError(null);
      refreshParticipants();
    };
    const onTrackSubscribed = (track: { attach: () => HTMLMediaElement }) => {
      const element = track.attach();
      element.autoplay = true;
      if (element instanceof HTMLVideoElement) {
        element.playsInline = true;
      }
      mediaContainerRef.current?.appendChild(element);
    };
    const onTrackUnsubscribed = (track: { detach: () => HTMLMediaElement[] }) => {
      detachTrack(track);
    };
    const onLocalTrackPublished = (publication: { track?: { attach: () => HTMLMediaElement } }) => {
      if (publication.track) onTrackSubscribed(publication.track);
    };
    const onLocalTrackUnpublished = (publication: { track?: { detach: () => HTMLMediaElement[] } }) => {
      if (publication.track) onTrackUnsubscribed(publication.track);
    };

    room.on(RoomEvent.Connected, verifyConnectedParticipant);
    room.on(RoomEvent.Reconnecting, () => setConnectionStatus('reconnecting'));
    room.on(RoomEvent.Reconnected, verifyConnectedParticipant);
    room.on(RoomEvent.Disconnected, () => {
      if (!disposed) {
        setConnectionStatus('disconnected');
        setParticipants([]);
      }
    });
    room.on(RoomEvent.ParticipantConnected, refreshParticipants);
    room.on(RoomEvent.ParticipantDisconnected, refreshParticipants);
    room.on(RoomEvent.TrackSubscribed, onTrackSubscribed);
    room.on(RoomEvent.TrackUnsubscribed, onTrackUnsubscribed);
    room.on(RoomEvent.LocalTrackPublished, onLocalTrackPublished);
    room.on(RoomEvent.LocalTrackUnpublished, onLocalTrackUnpublished);

    void room.connect(admission.wsUrl, admission.token)
      .then(() => {
        if (!disposed && room.state === ConnectionState.Connected) {
          verifyConnectedParticipant();
        }
      })
      .catch(() => {
        if (!disposed) {
          setConnectionError('Unable to connect to the classroom. Check your network and try again.');
          setConnectionStatus('error');
        }
      });

    return () => {
      disposed = true;
      room.removeAllListeners();
      void room.disconnect();
      roomRef.current = null;
    };
  }, [admission, expectedIdentity]);

  const setMicrophone = async () => {
    const room = roomRef.current;
    if (!room || connectionStatus !== 'connected' || !canPublish) return;
    try {
      await room.localParticipant.setMicrophoneEnabled(!microphoneEnabled);
      setMicrophoneEnabled(!microphoneEnabled);
    } catch {
      setConnectionError('Microphone access was denied or the device is unavailable.');
    }
  };

  const setCamera = async () => {
    const room = roomRef.current;
    if (!room || connectionStatus !== 'connected' || !canPublish) return;
    try {
      await room.localParticipant.setCameraEnabled(!cameraEnabled);
      setCameraEnabled(!cameraEnabled);
    } catch {
      setConnectionError('Camera access was denied or the device is unavailable.');
    }
  };

  return (
    <Card>
      <CardHeader className="flex flex-row items-center justify-between gap-4">
        <div>
          <CardTitle>Live classroom</CardTitle>
          <p className="mt-1 text-sm text-muted-foreground">
            {admission.roomName} · {connectionStatus === 'connected' ? 'Connected' : connectionStatus}
          </p>
        </div>
        <Button type="button" variant="outline" onClick={onLeave}>Leave room</Button>
      </CardHeader>
      <CardContent className="space-y-4">
        {connectionError && <p role="alert" className="text-sm text-destructive">{connectionError}</p>}
        <div ref={mediaContainerRef} className="grid min-h-40 gap-3 md:grid-cols-2" />
        <div aria-live="polite" className="text-sm">
          Connected participants: {participants.length ? participants.join(', ') : 'none'}
        </div>
        {connectionStatus === 'connected' && (
          canPublish
            ? (
              <div className="flex gap-2">
                <Button type="button" variant="outline" onClick={() => void setMicrophone()}>
                  {microphoneEnabled ? 'Mute microphone' : 'Enable microphone'}
                </Button>
                <Button type="button" variant="outline" onClick={() => void setCamera()}>
                  {cameraEnabled ? 'Turn camera off' : 'Enable camera'}
                </Button>
              </div>
            )
            : <p className="text-sm text-muted-foreground">Learner publishing is disabled for this admission.</p>
        )}
      </CardContent>
    </Card>
  );
}
