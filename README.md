# UI-RPG

UI RPG game project for class

**Mantošana**

Projektā tiek izmantota mantošana, kur klases Player un Enemy manto no Characters, bet FastZombie un PoisonZombie manto no Enemy. Tāpat ieroču klasēs Blade, PoisonBlade un CriticalBlade manto no Weapen.

**Enkapsulācija**

Enkapsulācija tiek nodrošināta ar private laukiem un SerializeField, piemēram, charName un poisonDamage. Dati tiek mainīti tikai caur metodēm, piemēram, TakeDamage(), kas kontrolē veselības izmaiņas.

**Polimorfisms**

Polimorfisms tiek izmantots ar Attack() un GetDamage() metodēm, kuras tiek pārdefinētas dažādās klasēs. Piemēram, FastZombie uzbrūk divas reizes, bet PoisonZombie pievieno poison.

**Abstrakcija**

Abstrakcija tiek realizēta ar abstract klasēm (Characters, Weapen), kas definē kopējo uzvedību, bet atstāj konkrēto realizāciju bērnu klasēm.

**Papildus uzdevumi**

3 dažādie ienaidnieki: zombie (pamata enemy), fasts zombie un poison zombie. Fast zombie uzbrūk 2 reizes, poison zombie uzbrūk un izraisa papildus poison damage.

3 dažādi ieroči: big knife (pamata ierocis), poison dagger un sharp dagger. Poison daggar noteiktam skaitam sitienu ir papildus damage, sharp dagger ir nejauša iespēja dot vairāk damage.

Līmeņu sistēma: sāk no level 1, lai paagstinātu līmeni ir jānogalina konkrēts skaits zombies kas paaugstinās pēc katra līmeņa, pēc katra līmeņa spēlētāju health atjaunojas.
