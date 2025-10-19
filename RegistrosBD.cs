using Formulario.Core;
using Microsoft.Win32;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formulario.Infrastructure
{
    public class RegistrosBD
    {
        private readonly string conexionString;

        public RegistrosBD(string connectionString)
        {
            this.conexionString = connectionString;
        }

            public List<Registro> GetRegistros()
            {
                const string sql = @" 
            SELECT Id, Nombre, Apellidos, Edad, Estatura, Telefono, Genero
            FROM registros
            ORDER BY Id DESC;";

                var lista = new List<Registro>();

                using (var connection = new MySqlConnection(conexionString))
                using (var cmd = new MySqlCommand(sql, connection))
                {
                    connection.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Registro
                            {
                                Id = reader.GetInt32("id"),
                                Nombre = reader.GetString("Nombre"),
                                Apellidos = reader.GetString("Apellidos"),
                                Estatura = reader.GetFloat("Estatura"),
                                Edad = reader.GetInt32("Edad"),
                                Telefono = reader.GetInt64("Telefono"),
                                Genero = reader.GetString("Genero")
                            });
                        }
                    }
                }

                return lista;
            }

            public List<Registro> BuscarUsuarios(string filtro)
            {
                string sql = @"
            SELECT Id, Nombre, Apellido, Telefono, Estatura, Edad, Genero
            FROM registros
            WHERE Nombre LIKE @Filtro OR Apellidos LIKE @Filtro OR
            Telefono LIKE @Filtro
            ORDER BY Id DESC;";

                var lista = new List<Registro>();

                using (var connection = new MySqlConnection(conexionString))
                using (var cmd = new MySqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@Filtro", $"%{filtro}%");
                    connection.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Registro
                            {
                                Id = reader.GetInt32("Id"),
                                Nombre = reader.GetString("Nombre"),
                                Apellidos = reader.GetString("Apellidos"),
                                Telefono = reader.GetInt64("Telefono"),
                                Estatura = reader.GetFloat("Estatura"),
                                Edad = reader.GetInt32("Edad"),
                                Genero = reader.GetString("Genero")
                            });
                        }
                    }
                }

                return lista;
            }

    }
}







