using System;

class CurveFitting
{
    static void Main()
    {
        #region Data
        double[] x = {67.53,11.75,20.87,3.51,74.29,68.49,4.25,34.97,17.29,76.56,
                      39.28,97.28,35.35,68.79,17.84,76.38,12.90,80.57,82.70,28.38};
        double[] y = {241.95,68.29,92.94,37.16,258.33,242.46,37.04,137.55,86.79,
                      270.25,154.74,336.08,143.59,242.51,85.56,268.30,64.93,
                      280.01,289.04,116.09};
        #endregion
        #region ConsoleOut
        Console.WriteLine("LINEAR FIT");
        double[] linear = PolyFit(x, y, 1);
        Console.WriteLine($"y = {linear[1]:F4}x + {linear[0]:F4}"); // slope first, then intercept

        Console.WriteLine("\n3RD DEGREE POLYNOMIAL FIT");
        double[] poly3 = PolyFit(x, y, 3);
        Console.WriteLine($"y = {poly3[3]:F4}x^³ + {poly3[2]:F4}x² + {poly3[1]:F4}x + {poly3[0]:F4}");

        Console.WriteLine("\n5TH DEGREE POLYNOMIAL FIT");
        double[] poly5 = PolyFit(x, y, 5);
        Console.WriteLine($"y = {poly5[5]:F4}x^⁵ + {poly5[4]:F4}x^⁴ + {poly5[3]:F4}x³ + {poly5[2]:F4}x² + {poly5[1]:F4}x + {poly5[0]:F4}");

        Console.WriteLine("\nEXPONENTIAL FIT");
        double[] expParams = ExpFit(x, y);
        Console.WriteLine($"y = {expParams[0]:F4} * e^({expParams[1]:F4}x)");

        Console.WriteLine("\nPOWER FIT");
        double[] powerParams = PowerFit(x, y);
        Console.WriteLine($"y = {powerParams[0]:F4} * x^{powerParams[1]:F4}");
        #endregion

    }

    static double[] PolyFit(double[] x, double[] y, int degree)
    {
        int n = x.Length;
        int m = degree + 1;

        double[,] A = new double[n, m];
        for (int i = 0; i < n; i++)
        {
            double val = 1.0;
            for (int j = 0; j < m; j++)
            {
                A[i, j] = val;
                val *= x[i];
            }
        }

        double[,] ATA = new double[m, m];
        double[] ATy = new double[m];
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < m; j++)
            {
                double sum = 0;
                for (int k = 0; k < n; k++)
                    sum += A[k, i] * A[k, j];
                ATA[i, j] = sum;
            }
            double sumY = 0;
            for (int k = 0; k < n; k++)
                sumY += A[k, i] * y[k];
            ATy[i] = sumY;
        }

        double[,] ATAinv = InvertMatrix(ATA);
        double[] coeff = new double[m];
        for (int i = 0; i < m; i++)
        {
            double sum = 0;
            for (int j = 0; j < m; j++)
                sum += ATAinv[i, j] * ATy[j];
            coeff[i] = sum;
        }

        return coeff;
    }

    static double[] ExpFit(double[] x, double[] y)
    {
        int n = x.Length;
        double[] lnY = new double[n];
        for (int i = 0; i < n; i++)
            lnY[i] = Math.Log(y[i]);

        double[] coeff = PolyFit(x, lnY, 1);
        double a = Math.Exp(coeff[0]);
        double b = coeff[1];
        return new double[] { a, b };
    }
    static double[] PowerFit(double[] x, double[] y)
    {
        int n = x.Length;
        double[] lnX = new double[n];
        double[] lnY = new double[n];
        for (int i = 0; i < n; i++)
        {
            lnX[i] = Math.Log(x[i]);
            lnY[i] = Math.Log(y[i]);
        }

        double[] coeff = PolyFit(lnX, lnY, 1);
        double a = Math.Exp(coeff[0]);
        double b = coeff[1];
        return new double[] { a, b };
    }

    static double[,] InvertMatrix(double[,] mat)
    {
        int n = mat.GetLength(0);
        double[,] a = new double[n, 2 * n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                a[i, j] = mat[i, j];
            a[i, n + i] = 1.0;
        }
        for (int i = 0; i < n; i++)
        {
            double diag = a[i, i];
            if (Math.Abs(diag) < 1e-12)
                throw new Exception("Matrix is singular");

            for (int j = 0; j < 2 * n; j++)
                a[i, j] /= diag;

            for (int k = 0; k < n; k++)
            {
                if (k == i) continue;
                double factor = a[k, i];
                for (int j = 0; j < 2 * n; j++)
                    a[k, j] -= factor * a[i, j];
            }
        }
        double[,] inv = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                inv[i, j] = a[i, j + n];
        return inv;
    }
}
