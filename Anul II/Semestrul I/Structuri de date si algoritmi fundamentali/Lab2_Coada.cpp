#include <iostream>
using namespace std;

struct Nod {
    int info;
    Nod* urm;
};

Nod* prim = NULL;
Nod* ultim = NULL;

void enqueue(int val) {
    Nod* nou = new Nod{val, NULL};
    if (!ultim) {
        prim = ultim = nou;
    } else {
        ultim->urm = nou;
        ultim = nou;
    }
}

void dequeue() {
    if (prim) {
        Nod* temp = prim;
        prim = prim->urm;
        delete temp;
        if (!prim) ultim = NULL;
    } else {
        cout << "Coada este deja vida.\n";
    }
}

void accesarePrimul() {
    if (prim) cout << "Primul din coada: " << prim->info << "\n";
    else cout << "Coada vida.\n";
}

void accesareUltimul() {
    if (ultim) cout << "Ultimul din coada: " << ultim->info << "\n";
    else cout << "Coada vida.\n";
}

void verificareCoadaVida() {
    if (!prim) cout << "Coada este vida.\n";
    else cout << "Coada nu este vida.\n";
}

void afisareCoada() {
    Nod* temp = prim;
    if (!temp) { cout << "Coada vida.\n"; return; }
    cout << "Coada (prim -> ultim): ";
    while (temp) {
        cout << temp->info << " ";
        temp = temp->urm;
    }
    cout << "\n";
}

int main() {
    int opt, val;
    while (true) {
        cout << "\n1. Enqueue\n2. Dequeue\n3. Accesare primul\n4. Accesare ultimul\n5. Verificare coada vida\n6. Afisare coada\nOrice altceva -> Iesire\nOptiune: ";
        if (!(cin >> opt)) break;
        if (opt == 1) { cout << "Valoare: "; cin >> val; enqueue(val); }
        else if (opt == 2) dequeue();
        else if (opt == 3) accesarePrimul();
        else if (opt == 4) accesareUltimul();
        else if (opt == 5) verificareCoadaVida();
        else if (opt == 6) afisareCoada();
        else break;
    }
    return 0;
}
