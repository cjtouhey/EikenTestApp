import {
    createUserWithEmailAndPassword,
    signInWithEmailAndPassword,
    signOut,
    onAuthStateChanged,
} from "firebase/auth";
import {
    collection,
    addDoc,
    query,
    where,
    orderBy,
    getDocs,
    serverTimestamp,
} from "firebase/firestore";
import { auth, db } from "./firebase";

export function signUp(email, password) {
    return createUserWithEmailAndPassword(auth, email, password);
}

export function login(email, password) {
    return signInWithEmailAndPassword(auth, email, password);
}

export function logout() {
    return signOut(auth);
}

export function watchUser(callback) {
    return onAuthStateChanged(auth, callback);
}

export async function saveTestScore(testName, score, maxScore) {
    const user = auth.currentUser;
    if (!user) throw new Error("Not signed in");

    return addDoc(collection(db, "scores"), {
        userId: user.uid,
        testName,
        score,
        maxScore,
        submittedAt: serverTimestamp(),
    });
}

export async function getMyScores() {
    const user = auth.currentUser;
    if (!user) throw new Error("Not signed in");

    const q = query(
        collection(db, "scores"),
        where("userId", "==", user.uid),
        orderBy("submittedAt", "desc")
    );

    const snapshot = await getDocs(q);
    return snapshot.docs.map((doc) => ({ id: doc.id, ...doc.data() }));
}
