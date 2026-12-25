import { initializeApp } from "firebase/app";
import { getAuth } from "firebase/auth";
import { getFirestore } from "firebase/firestore";

const firebaseConfig = {
    apiKey: "AIzaSyAa9J3mYchiRjaEzLgTil9qxTiskcABtEg",
    authDomain: "l4ulogin-d764c.firebaseapp.com",
    projectId: "l4ulogin-d764c",
    storageBucket: "l4ulogin-d764c.firebasestorage.app",
    messagingSenderId: "245298648172",
    appId: "1:245298648172:web:ccec239bbe62e3975eb449"
};

const app = initializeApp(firebaseConfig);

export const auth = getAuth(app);
export const db = getFirestore(app);
