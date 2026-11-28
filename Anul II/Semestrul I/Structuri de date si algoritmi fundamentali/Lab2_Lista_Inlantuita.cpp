#include <iostream>
using namespace std;

struct Nod {
    int info;
    Nod* urm;
};

Nod* cap = NULL;

void inserareInceput(int val) {
    Nod* nou = new Nod{val, cap};
    cap = nou;
}

void inserareSfarsit(int val) {
    Nod* nou = new Nod{val, NULL};
    if (!cap) { cap = nou; return; }
    Nod* temp = cap;
    while (temp->urm) temp = temp->urm;
    temp->urm = nou;
}

void inserareDupa(Nod* elem, int val) {
    if (!elem) return;
    Nod* nou = new Nod{val, elem->urm};
    elem->urm = nou;
}

Nod* cautareValoare(int val) {
    Nod* temp = cap;
    while (temp) {
        if (temp->info == val) return temp;
        temp = temp->urm;
    }
    return NULL;
}

Nod* accesareIndex(int index) {
    Nod* temp = cap;
    int i = 0;
    while (temp && i < index) {
        temp = temp->urm;
        i++;
    }
    return temp;
}

void stergerePrimul() {
    if (!cap) return;
    Nod* temp = cap;
    cap = cap->urm;
    delete temp;
}

void stergereUltimul() {
    if (!cap) return;
    if (!cap->urm) { delete cap; cap = NULL; return; }
    Nod* temp = cap;
    while (temp->urm->urm) temp = temp->urm;
    delete temp->urm;
    temp->urm = NULL;
}

void stergereDat(Nod* elem) {
    if (!cap || !elem) return;
    if (cap == elem) { stergerePrimul(); return; }
    Nod* temp = cap;
    while (temp->urm && temp->urm != elem) temp = temp->urm;
    if (temp->urm == elem) {
        temp->urm = elem->urm;
        delete elem;
    }
}

void afisare() {
    Nod* temp = cap;
    if(!temp) { cout << "Lista vida.\n"; return; }
    cout << "Lista curenta: ";
    while (temp) {
        cout << temp->info << " ";
        temp = temp->urm;
    }
    cout << "\n";
}

int main() {
    int opt, val, index;
    Nod* gasit;
    
    while (true) {
        cout << "\n1. Inserare la inceput\n2. Inserare la sfarsit\n3. Inserare dupa un element (cautat dupa valoare)\n";
        cout << "4. Cautare dupa valoare\n5. Accesare dupa index\n6. Sterge primul element\n7. Sterge ultimul element\n";
        cout << "8. Sterge element dat (cautat dupa val)\n9. Afisare\nOrice altceva -> Iesire\nOptiunea dvs: ";
        
        if (!(cin >> opt)) break;
        
        switch (opt) {
            case 1: cout << "Valoare: "; cin >> val; inserareInceput(val); break;
            case 2: cout << "Valoare: "; cin >> val; inserareSfarsit(val); break;
            case 3: 
                cout << "Valoarea elementului DUPA care se insereaza: "; cin >> val;
                gasit = cautareValoare(val);
                if (gasit) {
                    cout << "Noua valoare de inserat: "; cin >> val;
                    inserareDupa(gasit, val);
                } else cout << "Elementul nu a fost gasit!\n";
                break;
            case 4: 
                cout << "Valoare de cautat: "; cin >> val;
                gasit = cautareValoare(val);
                if (gasit) cout << "Element gasit la adresa: " << gasit << "\n";
                else cout << "Nu exista in lista.\n";
                break;
            case 5:
                cout << "Index (de la 0): "; cin >> index;
                gasit = accesareIndex(index);
                if (gasit) cout << "Valoarea de la indexul " << index << " este: " << gasit->info << "\n";
                else cout << "Index invalid!\n";
                break;
            case 6: stergerePrimul(); break;
            case 7: stergereUltimul(); break;
            case 8:
                cout << "Valoarea de sters: "; cin >> val;
                gasit = cautareValoare(val);
                if(gasit) stergereDat(gasit);
                else cout << "Nu a fost gasit elementul.\n";
                break;
            case 9: afisare(); break;
            default: return 0;
        }
    }
    return 0;
}
