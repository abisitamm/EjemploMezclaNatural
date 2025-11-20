namespace Ejemplo_MezclaNatural
{
    public partial class Form1 : Form
    {
        //Se crea un arreglo de empleados
        Empleado[] empleados = new Empleado[10]; // máximo 10 empleados
        int cantidad = 0;

        public Form1()
        {
            InitializeComponent();
        }

        //Agregar empleado al arreglo
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            //Validar que los campos no estén vacíos
            if (txtNombre.Text == "" || txtSalario.Text == "")
            {
                MessageBox.Show("Ingresa nombre y salario.");
                return;
            }
            //Validar que no se exceda el límite de empleados
            if (cantidad >= empleados.Length)
            {
                MessageBox.Show("Ya se alcanzó el límite de empleados.");
                return;
            }
            //Agregar empleado al arreglo
            decimal salario = decimal.Parse(txtSalario.Text);
            empleados[cantidad] = new Empleado(txtNombre.Text, salario);
            //Incrementar la cantidad de empleados
            cantidad = cantidad + 1;

            lstEmpleados.Items.Add(txtNombre.Text + " - $" + salario);
            txtNombre.Text = "";
            txtSalario.Text = "";

        }
        //Ordenar empleados por salario usando mezcla natural
        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            //Llamar al método de ordenamiento
            MezclaNaturalSort(empleados, cantidad);
            //Actualizar la lista de empleados ordenados
            lstEmpleados.Items.Clear();
            for (int i = 0; i < cantidad; i++)
            {
                lstEmpleados.Items.Add(empleados[i].Nombre + " - $" + empleados[i].Salario);
            }

            MessageBox.Show("Los empleados han sido ordenados por salario");
        }
        //Implementación del algoritmo de mezcla natural
        public void MezclaNaturalSort(Empleado[] arreglo, int tamaño)
        {
            //Arreglo auxiliar
            Empleado[] aux = new Empleado[tamaño];
            int ordenado = 0;

            while (ordenado == 0)
            {
                ordenado = 1;
                int inicio = 0;

                while (inicio < tamaño)
                {
                    int medio = inicio;
                    //Encontrar el final del primer subarreglo ordenado
                    while (medio + 1 < tamaño && arreglo[medio].Salario <= arreglo[medio + 1].Salario)
                    {
                        medio = medio + 1;
                    }

                    if (medio == tamaño - 1)
                    {
                        break;
                    }

                    int fin = medio + 1;
                    //Encontrar el final del segundo subarreglo ordenado
                    while (fin + 1 < tamaño && arreglo[fin].Salario <= arreglo[fin + 1].Salario)
                    {
                        fin = fin + 1;
                    }
                    //Mezclar los dos subarreglos encontrados
                    Mezclar(arreglo, aux, inicio, medio, fin);
                    ordenado = 0;
                    inicio = fin + 1;
                }
            }
        }

        // Método que mezcla dos subsecuencias ordenadas de empleados por salario
        private void Mezclar(Empleado[] arreglo, Empleado[] aux, int inicio, int medio, int fin)
        {
            int i = inicio;     // recorre la primera mitad
            int j = medio + 1;  // recorre la segunda mitad
            int k = inicio;     // índice para llenar el arreglo auxiliar

            // Comparamos salarios y copiamos el menor al arreglo auxiliar
            while ((i <= medio) && (j <= fin))
            {
                if (arreglo[i].Salario <= arreglo[j].Salario)
                    aux[k++] = arreglo[i++];
                else
                    aux[k++] = arreglo[j++];
            }

            // Copiamos los elementos restantes de la primera mitad
            while (i <= medio)
                aux[k++] = arreglo[i++];

            // Copiamos los elementos restantes de la segunda mitad
            while (j <= fin)
                aux[k++] = arreglo[j++];

            // Copiamos los elementos ordenados de vuelta al arreglo original
            for (int l = inicio; l <= fin; l++)
                arreglo[l] = aux[l];
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
