#include <iostream>
using namespace std;

struct Nod {
    int info;
    Nod* st;
    Nod* dr;
};

Nod* creareNod(int info) {
    Nod* nou = new Nod;
    nou->info = info;
    nou->st = nou->dr = NULL;
    return nou;
}

// Parcurgeri
void preordine(Nod* rad) {
    if (rad) {
        cout << rad->info << " ";
        preordine(rad->st);
        preordine(rad->dr);
    }
}

void inordine(Nod* rad) {
    if (rad) {
        inordine(rad->st);
        cout << rad->info << " ";
        inordine(rad->dr);
    }
}

void postordine(Nod* rad) {
    if (rad) {
        postordine(rad->st);
        postordine(rad->dr);
        cout << rad->info << " ";
    }
}

// Calcul numar noduri
int numarNoduri(Nod* rad) {
    if (!rad) return 0;
    return 1 + numarNoduri(rad->st) + numarNoduri(rad->dr);
}

// Calcul numar frunze
int numarFrunze(Nod* rad) {
    if (!rad) return 0;
    if (!rad->st && !rad->dr) return 1;
    return numarFrunze(rad->st) + numarFrunze(rad->dr);
}

// Calcul inaltime arbore (Suplimentar)
int inaltime(Nod* rad) {
    if (!rad) return 0;
    int hSt = inaltime(rad->st);
    int hDr = inaltime(rad->dr);
    return 1 + (hSt > hDr ? hSt : hDr);
}

int main() {
    /* 
       Crearea unui arbore binar de test
                1
               / \
              2   3
             / \
            4   5
    */
    Nod* radacina = creareNod(1);
    radacina->st = creareNod(2);
    radacina->dr = creareNod(3);
    radacina->st->st = creareNod(4);
    radacina->st->dr = creareNod(5);

    cout << "Parcurgere in Preordine: ";
    preordine(radacina); cout << "\n";

    cout << "Parcurgere in Inordine: ";
    inordine(radacina); cout << "\n";

    cout << "Parcurgere in Postordine: ";
    postordine(radacina); cout << "\n";

    cout << "Numar total de noduri: " << numarNoduri(radacina) << "\n";
    cout << "Numar de frunze: " << numarFrunze(radacina) << "\n";
    cout << "Inaltimea arborelui: " << inaltime(radacina) << "\n";

    return 0;
}
