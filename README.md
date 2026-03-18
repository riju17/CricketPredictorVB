# CricketPredictorVB

A beginner-friendly ASP.NET Web Forms project built with **VB.NET** that predicts a cricket match winner using a simple rule-based scoring engine.

## Overview

**Cricket Match Predictor** is a fun mini web app where users enter two teams and match conditions (toss winner, batting first side, and venue type) to get:

- Predicted winner
- Win probability (as a percentage)
- Confidence badge (Low / Medium / High)
- Match insight
- Commentary line

This project is designed for students learning Web Forms and VB.NET fundamentals.

## Features

- ASP.NET Web Forms UI with clean card-based layout
- VB.NET code-behind event handling
- Separate prediction business logic in `App_Code/PredictionEngine.vb`
- Input validation (required fields and custom rules)
- Reset button to clear form and hide result panel
- Responsive styling for desktop and mobile
- No database, no external API, no authentication

## Tech Stack

- ASP.NET Web Forms (.NET Framework 4.8)
- VB.NET
- HTML + CSS
- Minimal JavaScript: not required for this version

## Folder Structure

```text
CricketPredictorVB/
├── App_Code/
│   └── PredictionEngine.vb
├── Content/
│   └── Styles.css
├── Default.aspx
├── Default.aspx.vb
├── Web.config
├── .gitignore
└── README.md
```

## Prediction Logic (Simple Rule Engine)

Each team starts at `50` points.

Scoring rules:

- Toss winner gets `+5`
- Batting first team gets `+4`
- Chasing team gets `+3`
- Venue bonus:
  - Home of Team A => Team A `+8`
  - Home of Team B => Team B `+8`
  - Neutral => no home bonus
- Random factor `-5` to `+5` added to both teams
- Tie-break uses a tiny random adjustment

Probability:

- Winner probability is calculated from score share
- Then clamped between `35%` and `65%` for realistic demo-style output
- Confidence mapping:
  - `35-44` => Low
  - `45-54` => Medium
  - `55-65` => High

## How to Run Locally (Visual Studio Community)

1. Open **Visual Studio Community**.
2. Click **Create a new project**.
3. Choose **ASP.NET Web Application (.NET Framework)**.
4. Set project name to `CricketPredictorVB`.
5. Choose **VB.NET** as language.
6. Select **Empty** template.
7. Check **Web Forms** and click **Create**.
8. Replace generated files with the files in this repository:
   - `Default.aspx`
   - `Default.aspx.vb`
   - `App_Code/PredictionEngine.vb`
   - `Content/Styles.css`
   - `Web.config`
   - `.gitignore`
   - `README.md`
9. In **Solution Explorer**, ensure:
   - `Default.aspx` is marked as **Start Page** (right-click > Set as Start Page)
   - `PredictionEngine.vb` is inside `App_Code`
   - `Styles.css` is inside `Content`
10. Press `F5` (IIS Express) to run.

## Screenshots

Add project screenshots here:

- Home form
- Result card after prediction
- Mobile view

## Future Improvements

- Save match history in local file or lightweight storage
- Add player-based weighting inputs
- Add dark mode theme toggle
- Add score comparison chart visualization
- Export result card as image

## Author

Built as a beginner portfolio demo project for learning **VB.NET + ASP.NET Web Forms**.
