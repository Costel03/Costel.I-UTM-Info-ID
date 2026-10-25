#include <iostream>
using namespace std;

#define MAX 100
int lista[MAX];
int n = 0;

void introducere(int val, int poz) {
    if (n >= MAX) { cout << "Eroare: Lista este plina!\n"; return; }
    if (poz < 0 || poz > n) { cout << "Eroare: Pozitie invalida!\n"; return; }
    for (int i = n; i > poz; i--) {
        lista[i] = lista[i - 1];
    }
    lista[poz] = val;
    n++;
}

void stergere(int poz) {
    if (poz < 0 || poz >= n) { cout << "Eroare: Pozitie invalida!\n"; return; }
    int sters = lista[poz];
    for (int i = poz; i < n - 1; i++) {
        lista[i] = lista[i + 1];
    }
    n--;
    cout << "Elementul sters este: " << sters << "\n";
}

void accesare(int poz) {
    if (poz < 0 || poz >= n) { cout << "Eroare: Pozitie invalida!\n"; return; }
    cout << "Elementul de pe pozitia " << poz << " este: " << lista[poz] << "\n";
}

void modificare(int poz, int val_noua) {
    if (poz < 0 || poz >= n) { cout << "Eroare: Pozitie invalida!\n"; return; }
    lista[poz] = val_noua;
}

void creare() {
    int nr, val;
    cout << "Introduceti numarul de elemente al listei: ";
    cin >> nr;
    for (int i = 0; i < nr; i++) {
        cout << "Elementul " << i << ": ";
        cin >> val;
        introducere(val, n);
    }
}

void afisare() {
    if (n == 0) { cout << "Lista este vida.\n"; return; }
    cout << "Lista curenta: ";
    for (int i = 0; i < n; i++) {
        cout << lista[i] << " ";
    }
    cout << "\n";
}

int main() {
    int opt, val, poz;
    while (true) {
        cout << "\nMeniu:\n";
        cout << "1. Introducere elem\n";
        cout << "2. Stergere elem\n";
        cout << "3. Accesare elem\n";
        cout << "4. Modificare elem\n";
        cout << "5. Creare lista\n";
        cout << "6. Afisare lista\n";
        cout << "Orice alt input -> Iesire\n";
        cout << "Alegeti o optiune: ";
        
        if (!(cin >> opt)) break;
        
        switch (opt) {
            case 1:
                cout << "Valoare de introdus: "; cin >> val;
                cout << "Pozitia (0 - " << n << "): "; cin >> poz;
                introducere(val, poz);
                break;
            case 2:
                cout << "Pozitia elementului de sters: "; cin >> poz;
                stergere(poz);
                break;
            case 3:
                cout << "Pozitia elementului de accesat: "; cin >> poz;
                accesare(poz);
                break;
            case 4:
                cout << "Pozitia elementului de modificat: "; cin >> poz;
                cout << "Noua valoare: "; cin >> val;
                modificare(poz, val);
                break;
            case 5:
                creare();
                break;
            case 6:
                afisare();
                break;
            default:
                cout << "Iesire din program.\n";
                return 0;
        }
    }
    return 0;
}
