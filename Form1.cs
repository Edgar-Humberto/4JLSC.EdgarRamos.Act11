using Formulario.Core;
using Formulario.Infrastructure;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4JLSC.EdgarRamos.Act11
{
    public interface IRegistrosService
    {
        Task<List<Registro>> GetRegistrosAsync();
    }

    public partial class Form1 : Form
    {
        private const string ConexioSQL =
            "Server=localhost;Port=3306;Database=POO;Uid=root;Pw=1234";

        private readonly IRegistrosService _registrosService;

        public Form1()
        {
            InitializeComponent();
            _registrosService = new RegistrosBD(ConexioSQL);
            ConfigureDataGridView();
            this.Load += new EventHandler(Form1_Load);
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadRecordsAsync();
        }

        private void ConfigureDataGridView()
        {
            dgvRegistros.AutoGenerateColumns = true;
            dgvRegistros.ReadOnly = true;
            dgvRegistros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private async Task LoadRecordsAsync()
        {
            try
            {
                List<Registro> lista = await _registrosService.GetRegistrosAsync();
                dgvRegistros.DataSource = lista;
            }
            catch (Exception ex)
            {
                string errorMessage = $"Error al cargar registros: {ex.Message}";
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = tbBusqueda.Text.Trim();

            try
            {
                List<Registro> resultados;

                if (string.IsNullOrEmpty(filtro))
                {
                    resultados = registros.GetRegistros();
                }
                else
                {
                    resultados = registros.BuscarUsuarios(filtro);
                }

                dgvRegistros.DataSource = resultados;

                if (resultados.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros con ese criterio.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la búsqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            CargarRegistros();
        }
    }

    }
