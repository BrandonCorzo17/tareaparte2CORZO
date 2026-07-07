/*
 * =========================================================
 * Alumno: Brandon Corzo
 * Ciclo: V
 * Grupo: 1
 * Tema: Algoritmo Dijkstra y Floyd-Warshall (Windows Forms)
 * =========================================================
 */

using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimuladorGrafos
{
    public partial class Form1 : Form
    {
        // Controles de la interfaz
        private ComboBox cmbAlgoritmo;
        private ComboBox cmbNodoOrigen;
        private Button btnCalcular;
        private RichTextBox txtResultados;
        
        // la matriz de adyacencia del Grafo (Figura 1 de la guía)
        private int[,] matrizAdyacencia = {
            { -1, 10, 18, -1, -1, -1, -1 },
            { -1, -1,  6, -1,  3, -1, -1 },
            { -1, -1, -1,  3, -1, 20, -1 },
            { -1, -1,  2, -1, -1, -1,  2 },
            { -1, -1, -1,  6, -1, -1, 10 },
            { -1, -1, -1, -1, -1, -1, -1 },
            { -1, -1, 10, -1, -1,  5, -1 }
        };
        private int numeroNodos = 7;

        public Form1()
        {
            // se contruye la interfaz gráfica mediante código
            ConfigurarUI();
        }

        private void ConfigurarUI()
        {
            // Título de la ventana con tus datos
            this.Text = "Simulador Grafos - Brandon Corzo (Ciclo V - Grupo 1)";
            this.Size = new Size(520, 420);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblMetodo = new Label() { Text = "Seleccione Método:", Location = new Point(20, 20), AutoSize = true };
            cmbAlgoritmo = new ComboBox() { Location = new Point(150, 20), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbAlgoritmo.Items.AddRange(new string[] { "a. Algoritmo Dijkstra", "b. Algoritmo Floyd-Warshall" });
            cmbAlgoritmo.SelectedIndex = 0;

            Label lblNodo = new Label() { Text = "Nodo Inicial:", Location = new Point(20, 60), AutoSize = true };
            cmbNodoOrigen = new ComboBox() { Location = new Point(150, 60), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            for(int i = 1; i <= numeroNodos; i++) cmbNodoOrigen.Items.Add("Nodo " + i);
            cmbNodoOrigen.SelectedIndex = 0;

            btnCalcular = new Button() { Text = "Calcular Ruta Más Corta", Location = new Point(20, 100), Width = 330, Height = 35 };
            btnCalcular.BackColor = Color.LightGray;
            btnCalcular.Click += BtnCalcular_Click;

            txtResultados = new RichTextBox() { Location = new Point(20, 150), Width = 460, Height = 200, ReadOnly = true };
            txtResultados.Font = new Font("Consolas", 10);

            this.Controls.Add(lblMetodo);
            this.Controls.Add(cmbAlgoritmo);
            this.Controls.Add(lblNodo);
            this.Controls.Add(cmbNodoOrigen);
            this.Controls.Add(btnCalcular);
            this.Controls.Add(txtResultados);
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            int origen = cmbNodoOrigen.SelectedIndex;
            txtResultados.Clear();

            if (cmbAlgoritmo.SelectedIndex == 0)
            {
                EjecutarDijkstra(origen);
            }
            else
            {
                EjecutarFloydWarshall(origen);
            }
        }

        // ------
        // ALGORITMO DIJKSTRA
        // ------
        private void EjecutarDijkstra(int origen)
        {
            int[] distancias = new int[numeroNodos];
            bool[] visitados = new bool[numeroNodos];

            for (int i = 0; i < numeroNodos; i++)
            {
                distancias[i] = int.MaxValue;
                visitados[i] = false;
            }

            distancias[origen] = 0;

            for (int count = 0; count < numeroNodos - 1; count++)
            {
                int u = DistanciaMinima(distancias, visitados);
                if (u == -1) break;
                visitados[u] = true;

                for (int v = 0; v < numeroNodos; v++)
                {
                    if (!visitados[v] && matrizAdyacencia[u, v] != -1 && distancias[u] != int.MaxValue 
                        && distancias[u] + matrizAdyacencia[u, v] < distancias[v])
                    {
                        distancias[v] = distancias[u] + matrizAdyacencia[u, v];
                    }
                }
            }

            MostrarResultados("DIJKSTRA", origen, distancias);
        }

        private int DistanciaMinima(int[] distancias, bool[] visitados)
        {
            int min = int.MaxValue, min_index = -1;
            for (int v = 0; v < numeroNodos; v++)
            {
                if (visitados[v] == false && distancias[v] <= min)
                {
                    min = distancias[v];
                    min_index = v;
                }
            }
            return min_index;
        }

        // -----
        // ALGORITMO FLOYD-WARSHALL
        // ------
        private void EjecutarFloydWarshall(int origen)
        {
            int[,] dist = new int[numeroNodos, numeroNodos];
            int INF = 999999; 

            for (int i = 0; i < numeroNodos; i++)
            {
                for (int j = 0; j < numeroNodos; j++)
                {
                    if (i == j)
                        dist[i, j] = 0;
                    else if (matrizAdyacencia[i, j] != -1)
                        dist[i, j] = matrizAdyacencia[i, j];
                    else
                        dist[i, j] = INF;
                }
            }

            for (int k = 0; k < numeroNodos; k++)
            {
                for (int i = 0; i < numeroNodos; i++)
                {
                    for (int j = 0; j < numeroNodos; j++)
                    {
                        if (dist[i, k] + dist[k, j] < dist[i, j])
                        {
                            dist[i, j] = dist[i, k] + dist[k, j];
                        }
                    }
                }
            }

            int[] resultadosOrigen = new int[numeroNodos];
            for (int i = 0; i < numeroNodos; i++)
            {
                resultadosOrigen[i] = dist[origen, i];
            }

            MostrarResultados("FLOYD-WARSHALL", origen, resultadosOrigen, INF);
        }

        private void MostrarResultados(string metodo, int origen, int[] distancias, int inf = int.MaxValue)
        {
            txtResultados.AppendText($"--- RESULTADOS {metodo} ---\n");
            txtResultados.AppendText($"Cálculo de rutas partiendo desde el Nodo {origen + 1}:\n\n");
            
            for (int i = 0; i < numeroNodos; i++)
            {
                string distStr = (distancias[i] >= inf || distancias[i] == int.MaxValue) ? "Infinito (Inalcanzable)" : distancias[i].ToString();
                txtResultados.AppendText($" \u2192 Hacia Nodo {i + 1}: Distancia = {distStr}\n");
            }
        }
    }
}
