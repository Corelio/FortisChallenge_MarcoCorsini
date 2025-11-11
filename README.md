# 🧩 Fortis Technical Challenge — *by Marco Corsini*

> “When the orange cat starts doing zoomies… you know it’s been tested.” 🐈‍⬛💥

## 🧠 Overview
This project contains my complete implementation of the **Fortis Unity Technical Challenge**.
I had a **blast** working on it — I spent most of the weekend deep in Unity again after a while, and it felt amazing!
I wanted every part (logic, tests, and pipeline) to feel like something I’d proudly ship with a real production team.

---

## ✅ Challenge 1 — Player Jump Logic Tests
**File:** `Assets/Tests.EditMode/PlayerJumpLogicTests.cs`

Covers all key jump states:
- **Grounded**
- **PrepareToJump**
- **Jumping**
- **InFlight**
- **Landed**
- Plus early-release (“jump cut”) and descending logic

✅ *All tests passing*
📄 *Refactored PlayerJumpLogic into a class for clean unit testing*

---

## ✅ Challenge 2 — PlayMode Tests

### 🪙 Token / Collectible System
**File:** `Assets/Tests.PlayMode/TokenPlayModeTests.cs`
Covers:
- Valid token spawn positions (no wall overlaps)
- Player collection → sprite & animation switch
- Non-player overlaps (Enemy/Alien) ignored

### 💀 Player Death System
**File:** `Assets/Tests.PlayMode/PlayerDeathPlayModeTests.cs`
Covers:
- DeathZone trigger
- Enemy body collision
- Health reaching zero
- Control disabled on death
- Animator + audio updates verified
- Cinemachine safely handled through mock setup

### 👾 Enemy Path Validation
**File:** `Assets/Tests.PlayMode/EnemyPathPlayModeTests.cs`
Covers:
- Path respects walls and ground
- Detects missing ground or platform edges
- Degenerate (zero-length) path rejected

---

## ✅ Challenge 3 — CI/CD Pipeline

For this challenge, I designed a **continuous integration and delivery (CI/CD)** pipeline that automates testing and build validation every time new code is pushed or a pull request is opened.

### 🧩 **Goal**
Ensure that every commit to the project:
- Compiles successfully
- Passes **EditMode** and **PlayMode** tests automatically
- Optionally generates demo and release builds for QA verification

### ⚙️ **Pipeline Flow**

1. **Push or Pull Request Trigger**
   - When code is pushed to `main` or a PR is created, GitHub Actions automatically starts the pipeline.

2. **Checkout & Environment Setup**
   - The workflow checks out the repository and caches Unity editor files to speed up future runs.

3. **Run Unit Tests (EditMode + PlayMode)**
   - Unity runs both sets of tests headlessly.
   - Results are stored as XML or HTML artifacts for later review.

4. **Validation Stage**
   - If any test fails, the workflow stops and marks the build as failed.
   - If all tests pass, it proceeds to the build stage.

5. **Build Stage (optional)**
   - Two builds can be generated:
     - **Demo build:** includes extra logging, the OrangeCat debug overlay, and QA tools.
     - **Release build:** optimized for distribution, with debug and test features stripped.
   - Both builds are uploaded as GitHub artifacts.

6. **Status & Notifications**
   - GitHub automatically updates the pull request with pass/fail status.
   - Optionally, notifications (Slack, email) can be sent to the team.

### 📈 **Result**
This setup ensures that:
- Every change is tested and validated automatically.
- Team members can quickly access test reports or demo builds.
- The project remains stable and deployment-ready at all times.

---

## 🐈 Orange Cat — Demo-only “Zoomies Tester”
> A secret extra feature 🧡

When built with the `DEMO_BUILD` define, an orange cat icon appears in the corner:
- **Click Zoomies** → simulates random key presses for 60s
- **Touch Zoomies** → random screen taps for 60s
- Compiled out entirely in Release builds

**File:** `Assets/Scripts/Demo/OrangeCat.cs`
**Define:** `DEMO_BUILD`

---

## 🧪 Headless Test Runner (EditMode)

This project now includes a **headless test runner** built with Unity’s **Test Runner API**.
It allows running **EditMode tests** locally or in a CI/CD environment — no Unity Editor required.

### 💡 Purpose

For this example, the headless runner *simulates the CI/CD pipeline locally*.
It validates that all EditMode tests pass and produces machine-readable logs and summaries.

### 🧰 How to Run

```powershell
# From the project root
& "C:\Program Files\Unity\Hub\Editor\6000.2.8f1\Editor\Unity.exe" `
  -batchmode -nographics `
  -projectPath "$PWD" `
  -executeMethod RunEditModeTests.Run `
  -logFile ".\Artifacts\Logs\editmode.log" `
  -quit
```

### 📂 Output

```
Artifacts/
  Logs/editmode.log                 # Full Unity log
  TestResults/editmode-results.json # Summary (totals)
  TestResults/editmode-tests.ndjson # One line per test (with stack traces)
  TestResults/editmode-results.xml  # Full NUnit XML (for CI)
```

This lets you **verify test stability locally exactly as CI would** — before pushing any code.

---

## 🤖 AI-Powered Test Insights (Fortis QA Assistant)

This project now includes an **AI log analysis assistant** that transforms Unity test results into clear, actionable insights.

---

### 🧩 What It Does

After each **headless EditMode test run**, the script:

1. Reads the latest test artifacts (`editmode.log`, `editmode-results.xml`, `editmode-tests.ndjson`, etc.).
2. Sends a short summary of those files to **OpenAI’s o3-mini reasoning model**.
3. Gets back structured JSON describing:

   * How many tests passed or failed
   * Which tests failed (with cause and quick fix)
   * Suggestions to clean noisy logs
   * “Next steps” to improve CI/CD stability

Example output stored at `Artifacts/TestResults/ai_insights.json`:

```json
{
  "summary": {"total":15,"passed":14,"failed":1},
  "failures":[
    {
      "name":"PlayerJumpLogicTests.Grounded_NoInput_RemainsGrounded",
      "likely_cause":"Grounded state not persisting when idle",
      "quick_fix":"Review jump/ground detection and state transitions"
    }
  ],
  "hygiene":["Silence Unity Connect/Analytics warnings"],
  "next_steps":["Integrate this check into CI","Add regression tests for grounded logic"]
}
```

---

### 🧠 Why It’s Useful

It’s like having a QA lead reading your logs:

* Detects recurring issues automatically
* Suggests the **most probable cause**
* Proposes quick fixes and CI actions
* Costs only **a few cents per run**

---

### ⚙️ Setup (Windows Example — For Dummies 💡)

#### 1️⃣  Install Python

* Download from [python.org/downloads](https://www.python.org/downloads/)
* During setup, check ✅ **“Add python.exe to PATH”**

Verify:

```powershell
python --version
```

#### 2️⃣  Install the OpenAI SDK

```powershell
pip install --upgrade openai
```

#### 3️⃣  Create an OpenAI API key

1. Go to [https://platform.openai.com/api-keys](https://platform.openai.com/api-keys)
2. Click **“Create new secret key”**
3. Copy it — it will look like `sk-1234abcd...`

#### 4️⃣  Save the key permanently

Open PowerShell and run:

```powershell
setx OPENAI_API_KEY "sk-yourkeyhere"
```

Then **close and reopen** PowerShell and verify:

```powershell
echo $env:OPENAI_API_KEY
```

#### 5️⃣  Add a billing limit 💰

To avoid surprises:

* Go to [OpenAI Billing → Usage limits](https://platform.openai.com/settings/organization/billing/overview)
* Set a **hard monthly limit of $10** (more than enough!)

💵 *Typical cost per run: $0.01–$0.05 — so $10 covers 200+ runs.*

---

### ▶️ Run the AI Insights

Once your tests have run and the `Artifacts/` folder exists:

```powershell
python -u .\scripts\unity_test_ai.py
```

You’ll see:

```
[AI] Requesting insights from the model (inline text)…
[AI] Wrote insights → Artifacts\TestResults\ai_insights.json
```

Open the file to view the AI summary:

```bash
notepad Artifacts\TestResults\ai_insights.json
```

---

### 🧱 What You’ll Get Back

* A clear **summary** of test results
* The **failing test(s)** with cause and fix
* Suggestions to clean logs and stabilize builds
* All stored as structured JSON — ready for dashboards or CI reports

---

### 🧰 Folder Overview

```
scripts/
  unity_test_ai.py      # AI log analysis script
Artifacts/
  Logs/editmode.log     # Test runner logs
  TestResults/
    editmode-results.xml
    editmode-tests.ndjson
    ai_insights.json    # ✅ AI-generated summary
```

---

### 🚀 Why It’s Cool

This transforms a regular Unity test pipeline into an **intelligent QA assistant** that:

* Reads your test results,
* Explains what failed (and why),
* Suggests fixes,
* And costs less than a coffee ☕ per month.

---

## 🎯 Notes & Reflections

* Being back in Unity felt great — I forgot how much I love debugging physics at 2 AM 😅
* I’ve focused entirely on Fortis — my goal is to *earn a spot here*, not just finish a test.
* Added extra function, the orange cat. Something that I discussed with Allen during my HR Interview 🧡
* I also integrated **AI with Unity’s testing pipeline**, building the *Fortis QA Assistant* prototype. It was amazing to connect real test data to an AI analysis workflow — bringing Unity logs, test results, and automated insights together.
* I’m genuinely excited to share how this approach could help Fortis evolve testing into an intelligent, data-driven QA experience.

### 🧾 Example Output

The AI analyzed 15 tests — 14 passed and 1 failed — and returned structured insights:
(I forced the PlayerJumpLogicTests.Grounded_NoInput_RemainsGrounded to fail 😜)

```json
{
  "summary": {
    "total": 15,
    "passed": 14,
    "failed": 1,
    "skipped": 0
  },
  "failures": [
    {
      "name": "PlayerJumpLogicTests.Grounded_NoInput_RemainsGrounded",
      "message": "Expected: True But was: False",
      "top_stack_frame": "at PlayerJumpLogicTests.Grounded_NoInput_RemainsGrounded () [0x00065] in C:\\Users\\corsi\\Unity\\Fortis Prompt\\Assets\\Tests.EditMode\\PlayerJumpLogicTests.cs:313",
      "likely_cause": "The test indicates that the character did not remain grounded when no input was provided, suggesting an issue in the grounded state logic.",
      "quick_fix": "Review and adjust the jump/ground detection logic in the test and the corresponding game code to ensure correct state transitions."
    }
  ],
  "hygiene": [
    "Commit serialized changes for the LiberationSans SDF font asset to reduce versioning noise.",
    "Reduce excessive asset process logging to improve clarity.",
    "Clean up unused asset unloading logs for better log hygiene."
  ],
  "next_steps": [
    "Investigate the grounded state logic in the test and source code to address the false negative in test 'Grounded_NoInput_RemainsGrounded'.",
    "Integrate asset serialization commits and logging refinements into the CI process to minimize noise and improve diagnostic clarity."
  ]
}
```

## 🧡 Thank You

Thank you to **Allen** and the **Fortis team** for this opportunity — it’s been genuinely fun and challenging.
Can’t wait to show the final build (and the cat doing zoomies 🐾).

