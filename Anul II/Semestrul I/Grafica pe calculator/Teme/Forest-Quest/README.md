# Forest Quest

Joc 2D platformer creat pentru Unity 6 (6000.6.11f1).
Proiectul foloseste Universal Render Pipeline (URP) 17.6.
Asset-ul URP este configurat pentru Graphics si pentru toate nivelurile de calitate din proiect.

## Cum rulezi proiectul

1. Deschide Unity Hub.
2. Alege **Open** și selectează dosarul `Forest-Quest`.
3. Deschide o scenă goală și apasă **Play**.
4. Meniul „FOREST QUEST” este creat automat. Apasă **Joaca** pentru a începe.
5. Nu este nevoie să generezi manual scenele.

## Structura

- `Assets/Scripts/` - codul gameplay-ului
- `Assets/Scripts/ForestQuestBootstrap.cs` - creează meniul, nivelul și ecranul final la pornire
- `Assets/Settings/ForestQuest_URP.asset` - configurarea Universal Render Pipeline
- `Documentatie-Forest-Quest.rtf` - documentația proiectului

## Control

- `A/D` sau săgețile stânga/dreapta: deplasare
- `Space` sau săgeata sus: săritură
- Obiectiv: adună monedele și ajunge la steagul de final
- Nivel: parcurs extins, cu mai multe platforme, inamici și zone de pericol
- Monedele plutesc și se rotesc, iar personajul își animă brațele și picioarele în timpul deplasării
- Inamici: gândaci colorați patrulează; sari pe ei pentru a-i învinge sau evită-i
