using System.ComponentModel.DataAnnotations;

namespace LampOfWisdom.Backend.Options;

public sealed class ClassroomLiveKitOptions
{
    public const string SectionName = "ClassroomLiveKit";

    [Range(5, 300)]
    public int ReconciliationIntervalSeconds { get; set; } = 15;

    [Range(30, 3600)]
    public int TutorReconnectGraceSeconds { get; set; } = 300;

    [Range(1, 300)]
    public int ProvisioningRetryBaseSeconds { get; set; } = 5;

    [Range(5, 3600)]
    public int ProvisioningRetryMaxSeconds { get; set; } = 300;
}
