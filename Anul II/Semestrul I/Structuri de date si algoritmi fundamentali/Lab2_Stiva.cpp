#include <iostream>
using namespace std;

struct Nod {
    int info;
    Nod* urm;
};

Nod* varf = NULL;

void push(int val) {
    varf = new Nod{val, varf};
}

void pop() {
    if (varf) {
        Nod* temp = varf;
        varf = varf->urm;
        delete temp;
    } else {
        cout << "Stiva este deja vida.\n";
    }
}

void accesarePrimul() {
    if (varf) cout << "Elementul din varful stivei: " << varf->info << "\n";
    else cout << "Stiva vida.\n";
}

void verificareStivaVida() {
    if (!varf) cout << "Stiva este vida.\n";
    else cout << "Stiva nu este vida.\n";
}

void afisareStiva() {
    Nod* temp = varf;
    if (!temp) { cout << "Stiva vida.\n"; return; }
    cout << "Stiva (de la varf spre baza): ";
    while (temp) {
        cout << temp->info << " ";
        temp = temp->urm;
    }
    cout << "\n";
}

int main() {
    int opt, val;
    while (true) {
        cout << "\n1. Push\n2. Pop\n3. Accesare primul (varf)\n4. Verificare stiva vida\n5. Afisare stiva\nOrice altceva -> Iesire\nOptiune: ";
        if (!(cin >> opt)) break;
        if (opt == 1) { cout << "Valoare: "; cin >> val; push(val); }
        else if (opt == 2) pop();
        else if (opt == 3) accesarePrimul();
        else if (opt == 4) verificareStivaVida();
        else if (opt == 5) afisareStiva();
        else break;
    }
    return 0;
}
