// Import the functions you need from the SDKs you need
import { initializeApp } from "firebase/app";
import { getAnalytics } from "firebase/analytics";
import { getAuth } from "firebase/auth";
import { getFirestore } from "firebase/firestore";
import { getStorage } from "firebase/storage";
// TODO: Add SDKs for Firebase products that you want to use
// https://firebase.google.com/docs/web/setup#available-libraries

// Your web app's Firebase configuration
// For Firebase JS SDK v7.20.0 and later, measurementId is optional
const firebaseConfig = {
  apiKey: "AIzaSyAKOnwtZBwh2Jy7I2GaAteFHJiiUZCKHZ4",
  authDomain: "lampofwisdom-f1c07.firebaseapp.com",
  projectId: "lampofwisdom-f1c07",
  storageBucket: "lampofwisdom-f1c07.firebasestorage.app",
  messagingSenderId: "1028912747119",
  appId: "1:1028912747119:web:2eace06a8c6e742cfb339a",
  measurementId: "G-NM6P949WT2"
};

// Initialize Firebase
const app = initializeApp(firebaseConfig);
const analytics = getAnalytics(app);
const auth = getAuth(app);
const db = getFirestore(app);
const storage = getStorage(app);

export { app, analytics, auth, db, storage };