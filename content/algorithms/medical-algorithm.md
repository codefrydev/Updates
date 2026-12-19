---
title: "Medical algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A medical algorithm is a structured mathematical or rule-based model used to support clinical diagnosis, risk stratification, triage, and treatment decisions."
tags: ["Algorithms", "Foundations"]
keywords: ["Medical algorithm", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/medical-algorithm.png"
    alt: "Medical algorithm algorithm thumbnail"
---

A **medical algorithm** is a structured decision procedure, mathematical model, or rule-based workflow used in healthcare to standardize clinical test selection, diagnosis, risk prediction, triage, and treatment planning. Unlike general black-box software, medical algorithms emphasize **transparency**, **reproducibility**, and **clinical accountability**, appearing in forms ranging from paper nomograms and flowcharts to computerized clinical decision support systems (CDSS).

## Common Forms

{{< algo-sim algo="medical-algorithm" family="numerical" gif="../../algorithms/gifs/medical-algorithm.gif" alt="Step-by-step visualization of Medical algorithm" >}}

- **Decision Trees and Flowcharts:** Stepwise branching protocols (e.g., resuscitation guidelines, psychiatric medication algorithms) that map symptoms and test results to recommended actions.
- **Point-Based Clinical Risk Scores:** Additive scoring systems such as **qSOFA** (sepsis screening), **NEWS2** (early warning), **Wells' criteria** (pulmonary embolism), and **CHA₂DS₂-VASc** (stroke risk in atrial fibrillation).
- **Nomograms and Regression Models:** Continuous risk equations (e.g., logistic regression or Cox proportional hazards) that compute event probabilities:

$$P(\text{event} \mid \mathbf{x}) = \frac{1}{1 + e^{-(\beta_0 + \boldsymbol{\beta}^\top \mathbf{x})}}$$

- **Standardized Rule Languages:** Formalisms such as **Arden Syntax** encode clinical logic into portable Medical Logic Modules (MLMs) shared across hospital electronic health record (EHR) systems.

## Evaluation Metrics and Trade-offs

When validating a medical algorithm, practitioners balance discrimination, calibration, and clinical utility:

| Metric | Definition | Clinical Role |
| :--- | :--- | :--- |
| Sensitivity | $\text{TP} / (\text{TP} + \text{FN})$ | High sensitivity minimizes missed diagnoses in screening |
| Specificity | $\text{TN} / (\text{TN} + \text{FP})$ | High specificity avoids unnecessary invasive follow-ups |
| PPV / NPV | $P(\text{disease} \mid +)$ / $P(\text{healthy} \mid -)$ | Depends strongly on local disease prevalence |
| Calibration | Agreement between predicted $p$ and observed frequency | Essential for trustworthy risk communication |

### Bias, Transparency, and Privacy

- **Algorithmic Bias:** Models trained on historical healthcare utilization data can underestimate risk for underserved populations if access-to-care disparities are conflated with physiological need. Excluding non-causal demographic proxies and auditing subgroup calibration helps mitigate disparate harm.
- **Interpretability:** Additive scores and explicit rule trees allow clinicians to inspect *why* a recommendation was triggered and override it when patient context requires.
- **Privacy:** Deploying local, deterministic rule engines or federated learning avoids transmitting sensitive protected health information (PHI) to external services.

## C# Implementation (Clinical Risk Score Engine)

The following example implements a transparent, auditable clinical scoring framework demonstrated with the **qSOFA** (Quick Sequential Organ Failure Assessment) sepsis screening criteria.

```csharp
using System;
using System.Collections.Generic;

namespace Algorithms.Foundations;

public sealed record VitalSigns(
    int RespiratoryRatePerMin,
    int SystolicBloodPressureMmHg,
    int GlasgowComaScale);

public sealed record ClinicalAssessment(
    int Score,
    string RiskLevel,
    IReadOnlyList<string> TriggeredCriteria);

public static class QSofaAlgorithm
{
    /// <summary>
    /// Evaluates qSOFA criteria (0-3 points). A score >= 2 indicates elevated
    /// risk of poor outcomes from suspected infection.
    /// </summary>
    public static ClinicalAssessment Evaluate(VitalSigns vitals)
    {
        ArgumentNullException.ThrowIfNull(vitals);

        var triggered = new List<string>();

        if (vitals.RespiratoryRatePerMin >= 22)
            triggered.Add("Respiratory rate >= 22 breaths/min (+1)");

        if (vitals.SystolicBloodPressureMmHg <= 100)
            triggered.Add("Systolic blood pressure <= 100 mmHg (+1)");

        if (vitals.GlasgowComaScale < 15)
            triggered.Add("Altered mental status, GCS < 15 (+1)");

        int score = triggered.Count;
        string risk = score >= 2 ? "High Risk (Prompt sepsis evaluation)" : "Low Risk (Continue monitoring)";

        return new ClinicalAssessment(score, risk, triggered);
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})
