# 🏦 Simulateur de Crédit Immobilier

Application Windows Forms pour simuler le coût d'un crédit immobilier avec gestion complexe de l'assurance emprunteur.

L'assurance varie selon :

- **Profession** : Ingénieur informatique (-0.05%), Pilote de chasse (+0.15%), ou Standard
- **Conditions de santé** : Fumeur (+0.15%), Sportif (-0.05%), Cardiaque (+0.30%)

Ces impacts se cumulent sur une base de 0.30%, avec un plancher à 0%.

## Architecture

**Architecture Hexagonale** avec séparation claire des responsabilités :

- **Domain** : Logique métier complète (calculs, validations, règles)
- **UI (Windows Forms)** : Interface utilisateur qui appelle le Domain
- **Tests (xUnit)** : Suite de tests unitaires validant chaque règle

Le Domain est totalement indépendant de l'UI et pourrait fonctionner avec n'importe quel client (CLI, API REST, web, etc.).

## Design Patterns & SOLID

### Single Responsibility

- `Pret` : valide capital et durée
- `Emprunteur` : calcule le taux d'assurance
- `CalculateurAmortissement` : effectue les calculs financiers

### Open/Closed & Factory Pattern

```csharp
var bareme = BaremeTauxFactory.CreerBareme(AnneeBareme.Taux2026);
var calculateur = new CalculateurAmortissement(bareme);
```

Ajouter une nouvelle année ne nécessite que :

1. Créer une classe `BaremeTauxXXXX : AbstractBaremeTauxBase`
2. Ajouter l'année à l'enum `AnneeBareme`
3. Mettre à jour le switch dans `CreerBareme()`

Sans modification du code existant.

### Strategy Pattern

Les professions (`IProfession`) et conditions (`IConditionAssurance`) sont extensibles indépendamment.

### Builder Pattern

Construction fluide d'objets complexes :

```csharp
var emprunteur = new EmprunteurBuilder()
    .AjouterProfession(new IngenieurInformatique())
    .AjouterCondition(new Fumeur())
    .AjouterCondition(new Cardiaque())
    .Build();
```

### Dependency Inversion

`CalculateurAmortissement` dépend de l'interface `IBaremeTaux`, pas des implémentations concrètes.

## Avantages du Factory Pattern

**Sans Factory** : if/else imbriqués à chaque utilisation

```csharp
if (annee == 2020)
    bareme = new BaremeTaux2020();
else if (annee == 2026)
    bareme = new BaremeTaux2026();
```

**Avec Factory** : responsabilité centralisée

```csharp
var bareme = BaremeTauxFactory.CreerBareme(AnneeBareme.Taux2026);
```

`AbstractBaremeTauxBase` élimine la duplication : les deux implémentations partagent la même logique de recherche.

## Règles de Gestion

### Validation

- Capital : minimum 50 000€
- Durée : 9 à 25 ans

### Assurance Emprunteur

```
tauxAssurance = max(0.30% + impactProfession + Σ(impactConditions), 0%)
```

| Élément                | Impact |
| ---------------------- | ------ |
| Base                   | 0.30%  |
| Ingénieur informatique | -0.05% |
| Pilote de chasse       | +0.15% |
| Professionnel standard | 0%     |
| Fumeur                 | +0.15% |
| Sportif                | -0.05% |
| Cardiaque              | +0.30% |

Le plancher à 0% garantit qu'aucun emprunteur ne paie une assurance négative.

### Calcul de Mensualité

Formule de l'annuité constante :
$$M = C \times \frac{r(1+r)^n}{(1+r)^n - 1}$$

où :

- C = capital
- r = taux mensuel
- n = nombre de mois

### Amortissement

Chaque mois :

- Intérêts = capital restant × taux mensuel
- Capital remboursé = mensualité - intérêts
- Capital restant diminue progressivement

## Tests

Une suite complète de **tests unitaires (xUnit)** qui valide chaque règle métier de manière isolée.

### 📋 Que testent ces tests ?

#### Validation des données (Pret)

- Capital minimum accepté : **50 001€**
- Durée acceptée : **9 à 25 ans**
- Tous les niveaux de taux : Bon, Très Bon, Excellent

#### Calcul de l'assurance (Emprunteur)

- Cumul : profession + conditions s'ajoutent
- Plancher : l'assurance ne peut jamais être négative
- Professions : Ingénieur (-0.05%), Pilote (+0.15%), Standard (0%)
- Conditions : Fumeur (+0.15%), Cardiaque (+0.30%), Sportif (-0.05%)

#### Calculs financiers

- **2 vrais scénarios du TP CNAM** :
  - Ingénieur : 175k€ sur 25 ans
  - Pilote : 200k€ sur 15 ans
- Mensualité, intérêts, capital remboursé chaque mois

#### Design patterns

- **Builder** : construction fluide d'emprunteurs
- **Factory** : création de barèmes par année (2020, 2026)

### ▶️ Lancer les tests

```bash
dotnet test
```

## Installation & Lancement

### Prérequis

- Visual Studio 2022 ou VS Code + extension C#
- .NET 6.0 SDK (ou 7.0)

### Via Visual Studio

1. Ouvrir `CalculatriceCreditImmo.sln`
2. Compiler (Ctrl+Shift+B)
3. Lancer `CalculatriceCreditImmo.UI` (F5)

### Via CLI

```bash
dotnet build              # Compiler
dotnet test               # Tester
dotnet run --project CalculatriceCreditImmo.UI  # Lancer
```

## Structure du projet

```
CalculatriceCreditImmo.Domain/                ← Le cœur
├── Builders/
│   └── EmprunteurBuilder.cs                   ← Builder Pattern
├── DomainServices/
│   └── CalculateurAmortissement.cs            ← Tous les calculs
├── Entities/
│   ├── Pret.cs                                ← Validation capital/durée
│   └── Emprunteur.cs                          ← Calcul taux assurance
├── Enums/
│   ├── NiveauTaux.cs                          ← Bon/Très Bon/Excellent
│   └── AnneeTaux.cs                           ← 2020/2026
├── Factories/
│   └── BaremeTaux/
│       ├── IBaremeTaux.cs                     ← Interface
│       ├── BaremeTauxFactory.cs               ← Factory Pattern
│       └── Baremes/
│           ├── AbstractBaremeTauxBase.cs      ← Code commun
│           ├── BaremeTaux2020.cs              ← Taux 2020
│           └── BaremeTaux2026.cs              ← Taux 2026
├── Strategies/
│   ├── Professions/
│   │   ├── IProfession.cs                     ← Interface
│   │   └── Types/
│   │       ├── IngenieurInformatique.cs
│   │       ├── PiloteDeChasse.cs
│   │       └── ProfessionStandard.cs
│   └── ConditionsAssurance/
│       ├── IConditionAssurance.cs             ← Interface
│       └── Types/
│           ├── Fumeur.cs
│           ├── Sportif.cs
│           └── Cardiaque.cs
└── ValueObjects/
    └── ResultatSimulation.cs                  ← 5 métriques résultat

CalculatriceCreditImmo.Tests/                 ← Les vérifications
├── DomainServices/
│   └── CalculateurAmortissementTests.cs      ← 2 scénarios du TP
├── Entities/
│   ├── PretTests.cs
│   └── EmprunteurTests.cs
└── Builders/
    └── EmprunteurBuilderTests.cs

CalculatriceCreditImmo.UI/                    ← L'interface utilisateur
├── Program.cs
├── SimulationCreditForm.cs                   ← Formulaire principal
├── SimulationCreditForm.Designer.cs           ← Layout (généré)
├── EnumExtensions.cs                          ← Extension pour affichage
└── SimulationCreditForm.resx                  ← Ressources
```

## Résumé SOLID

| Principe                  | Implémentation                                       |
| ------------------------- | ---------------------------------------------------- |
| **S**ingle Responsibility | Chaque classe : une responsabilité                   |
| **O**pen/Closed           | Factory Pattern pour extensibilité sans modification |
| **L**iskov Substitution   | Implémentations `IBaremeTaux` interchangeables       |
| **I**nterface Segregation | `IProfession` et `IConditionAssurance` ciblées       |
| **D**ependency Inversion  | Dépendances sur interfaces, pas sur implémentations  |
