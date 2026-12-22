# Erorile sintactice: mesajele obtinute

Fiecare fisier a fost rulat cu `minilang <fisier> --arbore`.

| Fisier | Mesaj |
|---|---|
| 01_cuvant_cheie_ca_nume.txt | `Eroare sintactica la 1:5: se astepta un nume de variabila, s-a gasit 'while'` |
| 02_comentariu_cu_un_slash.txt | `Eroare sintactica la 1:1: se astepta o instructiune, s-a gasit '/'` |
| 03_declaratie_fara_punct_virgula.txt | `Eroare sintactica la 2:1: se astepta ';', s-a gasit 'print'` |
| 04_declaratie_fara_nume.txt | `Eroare sintactica la 1:5: se astepta un nume de variabila, s-a gasit '='` |
| 05_atribuire_catre_literal.txt | `Eroare sintactica la 2:1: se astepta o instructiune, s-a gasit '5'` |
| 06_atribuiri_inlantuite.txt | `Eroare sintactica la 3:7: se astepta ';', s-a gasit '='` |
| 07_egal_in_loc_de_atribuire.txt | `Eroare sintactica la 2:3: se astepta '=', s-a gasit '=='` |
| 08_expresie_ca_instructiune.txt | `Eroare sintactica la 2:3: se astepta '=', s-a gasit '+'` |
| 09_operand_lipsa.txt | `Eroare sintactica la 1:11: se astepta o expresie, s-a gasit ')'` |
| 10_paranteza_neinchisa.txt | `Eroare sintactica la 1:14: se astepta ')', s-a gasit ';'` |
| 11_operanzi_fara_operator.txt | `Eroare sintactica la 1:9: se astepta ')', s-a gasit '3'` |
| 12_operatori_consecutivi.txt | `Eroare sintactica la 1:11: se astepta o expresie, s-a gasit '/'` |
| 13_operator_diferit_gresit.txt | `Eroare sintactica la 3:11: se astepta o expresie, s-a gasit '>'` |
| 14_operator_mic_egal_inversat.txt | `Eroare sintactica la 3:9: se astepta ')', s-a gasit '='` |
| 15_and_in_loc_de_si.txt | `Eroare sintactica la 3:9: se astepta ')', s-a gasit 'and'` |
| 16_print_fara_paranteze.txt | `Eroare sintactica la 2:7: se astepta '(', s-a gasit 'x'` |
| 17_print_fara_argument.txt | `Eroare sintactica la 1:7: se astepta o expresie, s-a gasit ')'` |
| 18_read_cu_expresie.txt | `Eroare sintactica la 2:8: se astepta ')', s-a gasit '+'` |
| 19_read_cu_literal.txt | `Eroare sintactica la 1:6: se astepta un nume de variabila, s-a gasit '5'` |
| 20_lipsa_punct_virgula_la_final.txt | `Eroare sintactica la 2:1: se astepta ';', s-a gasit sfarsitul fisierului` |
| 21_atribuire_in_conditie.txt | `Eroare sintactica la 2:7: se astepta ')', s-a gasit '='` |
| 22_if_fara_paranteze.txt | `Eroare sintactica la 2:4: se astepta '(', s-a gasit 'x'` |
| 23_else_fara_if.txt | `Eroare sintactica la 1:1: se astepta o instructiune, s-a gasit 'else'` |
| 24_if_fara_instructiune.txt | `Eroare sintactica la 2:12: se astepta o instructiune, s-a gasit 'else'` |
| 25_while_cu_instructiune_vida.txt | `Eroare sintactica la 2:14: se astepta o instructiune, s-a gasit ';'` |
| 26_while_fara_paranteze.txt | `Eroare sintactica la 2:7: se astepta '(', s-a gasit 'i'` |
| 27_bloc_neinchis.txt | `Eroare sintactica la 3:1: se astepta '}', s-a gasit sfarsitul fisierului` |
| 28_acolada_in_plus.txt | `Eroare sintactica la 2:1: se astepta o instructiune, s-a gasit '}'` |
| 29_imbricare_prea_adanca.txt | `Eroare sintactica la 1:506: imbricare prea adanca (peste 500 de niveluri)` |
| 30_conversie_fara_paranteze.txt | `Eroare sintactica la 1:7: se astepta o expresie, s-a gasit 'int'` |
| 31_conversie_neinchisa.txt | `Eroare sintactica la 1:15: se astepta ')', s-a gasit ';'` |
