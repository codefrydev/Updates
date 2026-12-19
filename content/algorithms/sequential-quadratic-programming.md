---
title: "Sequential quadratic programming"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An iterative method for constrained nonlinear optimization that solves a sequence of quadratic programming subproblems."
tags: ["Algorithms", "Optimization"]
keywords: ["Sequential quadratic programming", "Algorithms", "Optimization", "KKT conditions", "Nonlinear programming"]
cover:
    image: "algorithms/covers/sequential-quadratic-programming.png"
    alt: "Sequential quadratic programming algorithm thumbnail"
---

**Sequential quadratic programming (SQP)** is an iterative method for solving constrained nonlinear optimization problems where the objective function and constraints are twice continuously differentiable. At each iteration, SQP approximates the nonlinear problem by a **quadratic programming (QP) subproblem**—minimizing a quadratic model of the Lagrangian subject to a linearization of the constraints—and uses the solution as a search direction.

When the problem is unconstrained, SQP reduces to Newton's method for finding a stationary point of the objective. When only equality constraints are present, it is equivalent to applying Newton's method directly to the Karush–Kuhn–Tucker (KKT) optimality conditions.

## Problem Formulation

{{< algo-sim algo="sequential-quadratic-programming" family="optimization" gif="../../algorithms/gifs/sequential-quadratic-programming.gif" alt="Step-by-step visualization of Sequential quadratic programming" >}}

Consider a general nonlinear program:

$$
\begin{aligned}
\min_{x \in \mathbb{R}^n} \quad & f(x) \cr
\text{subject to} \quad & g(x) = 0 \cr
& h(x) \ge 0
\end{aligned}
$$

where $f : \mathbb{R}^n \to \mathbb{R}$, $g : \mathbb{R}^n \to \mathbb{R}^{m_E}$, and $h : \mathbb{R}^n \to \mathbb{R}^{m_I}$. The Lagrangian associated with this problem is:

$$
\mathcal{L}(x, \lambda, \sigma) = f(x) - \sigma^T g(x) - \lambda^T h(x)
$$

where $\sigma \in \mathbb{R}^{m_E}$ and $\lambda \in \mathbb{R}_{\ge 0}^{m_I}$ are the Lagrange multipliers.

## How the Algorithm Works

### Equality-Constrained Case

When there are no inequality constraints ($m_I = 0$), the first-order KKT optimality conditions are:

$$
\nabla \mathcal{L}(x, \sigma) = \begin{pmatrix} \nabla f(x) - J_g(x)^T \sigma \cr -g(x) \end{pmatrix} = 0
$$

where $J_g(x)$ is the Jacobian matrix of $g(x)$. Linearizing this nonlinear system at the current iterate $(x_k, \sigma_k)$ yields the Newton step $(d_x, d_\sigma)$:

$$
\begin{pmatrix} H_k & -J_g(x_k)^T \cr -J_g(x_k) & 0 \end{pmatrix} \begin{pmatrix} d_x \cr d_\sigma \end{pmatrix} = -\begin{pmatrix} \nabla f(x_k) - J_g(x_k)^T \sigma_k \cr -g(x_k) \end{pmatrix}
$$

where $H_k = \nabla_{xx}^2 \mathcal{L}(x_k, \sigma_k)$ is the Hessian of the Lagrangian. Equivalently, $d_x$ is the solution to the equality-constrained QP subproblem:

$$
\begin{aligned}
\min_{d \in \mathbb{R}^n} \quad & \nabla f(x_k)^T d + \frac{1}{2} d^T H_k d \cr
\text{subject to} \quad & g(x_k) + J_g(x_k) d = 0
\end{aligned}
$$

### Inequality-Constrained Case

When inequality constraints are present ($m_I > 0$), the local quadratic model becomes:

$$
\begin{aligned}
\min_{d \in \mathbb{R}^n} \quad & \nabla f(x_k)^T d + \frac{1}{2} d^T H_k d \cr
\text{subject to} \quad & g(x_k) + J_g(x_k) d = 0 \cr
& h(x_k) + J_h(x_k) d \ge 0
\end{aligned}
$$

Solving this QP subproblem produces both the primal step $d_x$ and updated multiplier estimates $(\lambda_{\text{QP}}, \sigma_{\text{QP}})$. The iterate is then updated via a step size $\alpha_k \in (0, 1]$:

$$
x_{k+1} = x_k + \alpha_k d_x, \qquad \lambda_{k+1} = \lambda_k + \alpha_k (\lambda_{\text{QP}} - \lambda_k), \qquad \sigma_{k+1} = \sigma_k + \alpha_k (\sigma_{\text{QP}} - \sigma_k)
$$

## Practical Considerations

A naive Newton-KKT iteration can diverge or fail when started far from a solution. Production SQP solvers incorporate several safeguards:

- **Quasi-Newton Hessian Approximations:** Computing exact second derivatives $\nabla_{xx}^2 \mathcal{L}$ is often expensive, and the exact Hessian may not be positive definite. Solvers commonly maintain a positive-definite BFGS (or damped BFGS) approximation $B_k \approx \nabla_{xx}^2 \mathcal{L}$ so every QP subproblem is strictly convex.
- **Globalization (Line Search or Trust Region):** To ensure convergence from arbitrary starting points, step sizes $\alpha_k$ are chosen using an $\ell_1$ merit function—such as $\phi_1(x; \mu) = f(x) + \mu (\|g(x)\|_1 + \|\max(0, -h(x))\|_1)$—or a **filter method** that balances reducing $f(x)$ against reducing constraint violation.
- **Infeasible Subproblems:** Linearized constraints can occasionally become inconsistent even when the original nonlinear problem is feasible. Solvers handle this with elastic/$\ell_1$-penalized slack variables or a dedicated feasibility restoration phase.

## Complexity and Trade-offs

| Aspect | Behavior |
| :--- | :--- |
| **Local Convergence** | Quadratic with exact Hessian; superlinear with BFGS |
| **Per-Iteration Cost** | Dominated by solving an $n$-variable QP subproblem ($O((n + m)^3)$ dense) |
| **Strengths** | Few function evaluations; handles tight nonlinear constraints well |
| **Weaknesses** | Sensitive to infeasible linearizations; costly when $n$ is very large without sparsity |

SQP is widely used in trajectory optimization, model predictive control (MPC), chemical process engineering, and structural design—particularly when objective and constraint evaluations are expensive and $n$ is small to moderate.

## C# Implementation

The following self-contained C# implementation demonstrates an equality-constrained SQP solver using finite-difference derivatives, a damped identity-regularized Hessian, KKT system solves, and an $\ell_1$ merit-function backtracking line search.

```csharp
using System;

public static class SequentialQuadraticProgramming
{
    public sealed record Result(double[] X, double[] Multipliers, double Objective, int Iterations, bool Converged);

    /// <summary>
    /// Minimizes f(x) subject to g(x) = 0 using equality-constrained SQP.
    /// </summary>
    public static Result SolveEquality(
        Func<double[], double> objective,
        Func<double[], double[]> equalityConstraints,
        double[] initialX,
        int maxIterations = 100,
        double tolerance = 1e-8)
    {
        int n = initialX.Length;
        double[] x = (double[])initialX.Clone();
        double[] g = equalityConstraints(x);
        int m = g.Length;
        double[] sigma = new double[m];
        double penalty = 10.0;

        for (int iter = 0; iter < maxIterations; iter++)
        {
            double f = objective(x);
            double[] gradF = FiniteDiffGradient(objective, x);
            double[,] jacG = FiniteDiffJacobian(equalityConstraints, x, m);

            // Check KKT stationarity and primal feasibility
            double kktResidual = 0.0;
            for (int i = 0; i < n; i++)
            {
                double lagGrad = gradF[i];
                for (int j = 0; j < m; j++)
                    lagGrad -= jacG[j, i] * sigma[j];
                kktResidual = Math.Max(kktResidual, Math.Abs(lagGrad));
            }
            for (int j = 0; j < m; j++)
                kktResidual = Math.Max(kktResidual, Math.Abs(g[j]));

            if (kktResidual < tolerance)
                return new Result(x, sigma, f, iter, true);

            // Build Lagrangian Hessian approximation (finite-difference + positive-definite regularization)
            double[,] hess = FiniteDiffLagrangianHessian(objective, equalityConstraints, x, sigma);
            RegularizePositiveDefinite(hess, 1e-4);

            // Assemble KKT matrix:
            // [ H    -J^T ] [ dx     ]   [ -(gradF - J^T sigma) ]
            // [ -J    0   ] [ dSigma ] = [  g                   ]
            int dim = n + m;
            double[,] kkt = new double[dim, dim];
            double[] rhs = new double[dim];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    kkt[i, j] = hess[i, j];

                double lagGrad = gradF[i];
                for (int j = 0; j < m; j++)
                {
                    kkt[i, n + j] = -jacG[j, i];
                    kkt[n + j, i] = -jacG[j, i];
                    lagGrad -= jacG[j, i] * sigma[j];
                }
                rhs[i] = -lagGrad;
            }
            for (int j = 0; j < m; j++)
                rhs[n + j] = g[j];

            double[] step = SolveLinearSystem(kkt, rhs);
            double[] dx = new double[n];
            double[] dSigma = new double[m];
            Array.Copy(step, 0, dx, 0, n);
            Array.Copy(step, n, dSigma, 0, m);

            // Update L1 merit penalty parameter
            double maxSigma = 0.0;
            for (int j = 0; j < m; j++)
                maxSigma = Math.Max(maxSigma, Math.Abs(sigma[j] + dSigma[j]));
            penalty = Math.Max(penalty, maxSigma + 1.0);

            // Backtracking line search on L1 merit function
            double merit0 = Merit(f, g, penalty);
            double alpha = 1.0;
            double[] nextX = new double[n];
            double[] nextG = g;
            double nextF = f;

            for (int ls = 0; ls < 25; ls++)
            {
                for (int i = 0; i < n; i++)
                    nextX[i] = x[i] + alpha * dx[i];

                nextF = objective(nextX);
                nextG = equalityConstraints(nextX);
                if (Merit(nextF, nextG, penalty) < merit0 - 1e-4 * alpha * Norm1(g))
                    break;

                alpha *= 0.5;
            }

            x = nextX;
            g = nextG;
            for (int j = 0; j < m; j++)
                sigma[j] += alpha * dSigma[j];
        }

        return new Result(x, sigma, objective(x), maxIterations, false);
    }

    private static double Merit(double f, double[] g, double penalty) => f + penalty * Norm1(g);

    private static double Norm1(double[] v)
    {
        double sum = 0.0;
        for (int i = 0; i < v.Length; i++)
            sum += Math.Abs(v[i]);
        return sum;
    }

    private static double[] FiniteDiffGradient(Func<double[], double> f, double[] x, double eps = 1e-6)
    {
        int n = x.Length;
        double[] grad = new double[n];
        double[] xp = (double[])x.Clone();
        double[] xm = (double[])x.Clone();
        for (int i = 0; i < n; i++)
        {
            xp[i] = x[i] + eps;
            xm[i] = x[i] - eps;
            grad[i] = (f(xp) - f(xm)) / (2.0 * eps);
            xp[i] = x[i];
            xm[i] = x[i];
        }
        return grad;
    }

    private static double[,] FiniteDiffJacobian(Func<double[], double[]> g, double[] x, int m, double eps = 1e-6)
    {
        int n = x.Length;
        double[,] jac = new double[m, n];
        double[] xp = (double[])x.Clone();
        double[] xm = (double[])x.Clone();
        for (int j = 0; j < n; j++)
        {
            xp[j] = x[j] + eps;
            xm[j] = x[j] - eps;
            double[] gp = g(xp);
            double[] gm = g(xm);
            for (int i = 0; i < m; i++)
                jac[i, j] = (gp[i] - gm[i]) / (2.0 * eps);
            xp[j] = x[j];
            xm[j] = x[j];
        }
        return jac;
    }

    private static double[,] FiniteDiffLagrangianHessian(
        Func<double[], double> objective,
        Func<double[], double[]> constraints,
        double[] x,
        double[] sigma,
        double eps = 1e-5)
    {
        double Lag(double[] pt)
        {
            double val = objective(pt);
            double[] c = constraints(pt);
            for (int j = 0; j < sigma.Length; j++)
                val -= sigma[j] * c[j];
            return val;
        }

        int n = x.Length;
        double[,] hess = new double[n, n];
        double[] xWork = (double[])x.Clone();
        double f0 = Lag(x);

        for (int i = 0; i < n; i++)
        {
            xWork[i] = x[i] + eps;
            double fp = Lag(xWork);
            xWork[i] = x[i] - eps;
            double fm = Lag(xWork);
            hess[i, i] = (fp - 2.0 * f0 + fm) / (eps * eps);
            xWork[i] = x[i];

            for (int j = i + 1; j < n; j++)
            {
                xWork[i] = x[i] + eps; xWork[j] = x[j] + eps; double fpp = Lag(xWork);
                xWork[i] = x[i] + eps; xWork[j] = x[j] - eps; double fpm = Lag(xWork);
                xWork[i] = x[i] - eps; xWork[j] = x[j] + eps; double fmp = Lag(xWork);
                xWork[i] = x[i] - eps; xWork[j] = x[j] - eps; double fmm = Lag(xWork);
                double mixed = (fpp - fpm - fmp + fmm) / (4.0 * eps * eps);
                hess[i, j] = mixed;
                hess[j, i] = mixed;
                xWork[i] = x[i];
                xWork[j] = x[j];
            }
        }
        return hess;
    }

    private static void RegularizePositiveDefinite(double[,] matrix, double minDiag)
    {
        int n = matrix.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            double rowSum = 0.0;
            for (int j = 0; j < n; j++)
                if (i != j) rowSum += Math.Abs(matrix[i, j]);
            if (matrix[i, i] < rowSum + minDiag)
                matrix[i, i] = rowSum + minDiag;
        }
    }

    private static double[] SolveLinearSystem(double[,] a, double[] b)
    {
        int n = b.Length;
        double[,] mat = (double[,])a.Clone();
        double[] rhs = (double[])b.Clone();

        for (int col = 0; col < n; col++)
        {
            int pivot = col;
            for (int row = col + 1; row < n; row++)
                if (Math.Abs(mat[row, col]) > Math.Abs(mat[pivot, col]))
                    pivot = row;

            for (int k = col; k < n; k++)
                (mat[col, k], mat[pivot, k]) = (mat[pivot, k], mat[col, k]);
            (rhs[col], rhs[pivot]) = (rhs[pivot], rhs[col]);

            double diag = mat[col, col];
            if (Math.Abs(diag) < 1e-14)
                throw new InvalidOperationException("Singular KKT matrix.");

            for (int row = col + 1; row < n; row++)
            {
                double factor = mat[row, col] / diag;
                for (int k = col; k < n; k++)
                    mat[row, k] -= factor * mat[col, k];
                rhs[row] -= factor * rhs[col];
            }
        }

        double[] sol = new double[n];
        for (int i = n - 1; i >= 0; i--)
        {
            double sum = rhs[i];
            for (int j = i + 1; j < n; j++)
                sum -= mat[i, j] * sol[j];
            sol[i] = sum / mat[i, i];
        }
        return sol;
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
