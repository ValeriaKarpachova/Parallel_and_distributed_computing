#include <iostream>
#include <omp.h>
#include <cmath>
#include <iomanip>

using namespace std;

double f(double x, double y) {
    return x * y + x * x * y * y;
}

double poslidovne_integral(double x_min, double x_max,
    double y_min, double y_max,
    int nx, int ny)
{
    double hx = (x_max - x_min) / nx;
    double hy = (y_max - y_min) / ny;
    double result = 0.0;

    for (int i = 0; i < nx; i++) {
        double x = x_min + (i + 0.5) * hx;
        for (int j = 0; j < ny; j++) {
            double y = y_min + (j + 0.5) * hy;
            result += f(x, y);
        }
    }

    return result * hx * hy;
}

double paralelne_integral(double x_min, double x_max,
    double y_min, double y_max,
    int nx, int ny,
    int kilkist_potokiv)
{
    double hx = (x_max - x_min) / nx;
    double hy = (y_max - y_min) / ny;
    double result = 0.0;

    omp_set_num_threads(kilkist_potokiv);

#pragma omp parallel for reduction(+:result) schedule(dynamic)
    for (int i = 0; i < nx; i++) {
        double x = x_min + (i + 0.5) * hx;
        double lokalna_suma = 0.0;
        for (int j = 0; j < ny; j++) {
            double y = y_min + (j + 0.5) * hy;
            lokalna_suma += f(x, y);
        }
        result += lokalna_suma;
    }

    return result * hx * hy;
}

int main() {
    const double X_MIN = -5.0, X_MAX = 2.0;
    const double Y_MIN = -10.0, Y_MAX = 10.0;

    const int NX = 10000;
    const int NY = 10000;

    int potoki[] = { 2, 4, 8, 12 };
    int kilkist_variantiv = 4;

    cout << fixed << setprecision(6);
    cout << "================================================\n";
    cout << "  Подвiйний iнтеграл: integral integral(xy + x^2*y^2) dxdy\n";
    cout << "  x в [-5, 2],  y в [-10, 10]\n";
    cout << "  Кiлькiсть розбиттiв: " << NX << " x " << NY << "\n";
    cout << "================================================\n\n";

    cout << "  Логiчних ядер (ОС)    : " << omp_get_num_procs() << "\n";
    cout << "  Макс. потокiв OpenMP  : " << omp_get_max_threads() << "\n\n";


    cout << "[ ПОСЛIДОВНЕ ОБЧИСЛЕННЯ ]\n";
    double t1 = omp_get_wtime();
    double poslidovnyy = poslidovne_integral(X_MIN, X_MAX, Y_MIN, Y_MAX, NX, NY);
    double t2 = omp_get_wtime();
    double chas_poslidovnyy = t2 - t1;

    cout << "  Результат : " << poslidovnyy << "\n";
    cout << "  Час       : " << chas_poslidovnyy << " сек\n\n";
    cout << "------------------------------------------------\n\n";

    cout << "[ ПАРАЛЕЛЬНI ОБЧИСЛЕННЯ ]\n\n";

    for (int k = 0; k < kilkist_variantiv; k++) {
        int np = potoki[k];

        double t3 = omp_get_wtime();
        double paralel = paralelne_integral(X_MIN, X_MAX, Y_MIN, Y_MAX,
            NX, NY, np);
        double t4 = omp_get_wtime();
        double chas_paralel = t4 - t3;

        double pryskorennya = chas_poslidovnyy / chas_paralel;

        double efektyvnist = (pryskorennya / np) * 100.0;

        cout << "  Кiлькiсть потокiв : " << np << "\n";
        cout << "  Результат         : " << paralel << "\n";
        cout << "  Час               : " << chas_paralel << " сек\n";
        cout << "  Прискорення       : " << pryskorennya << "x\n";
        cout << "  Ефективнiсть      : " << efektyvnist << "%\n";
        cout << "------------------------------------------------\n\n";
    }
    return 0;
}