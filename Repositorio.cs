using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace FinanzasIntereses
{
    public class Repositorio
    {
        private readonly string _connectionString;

        public Repositorio(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ── Movimientos ────────────────────────────────────────────────

        public List<Movimiento> ObtenerMovimientos()
        {
            var lista = new List<Movimiento>();
            const string sql = "SELECT Id, Fecha, Monto, Tipo, Descripcion FROM Movimientos ORDER BY Fecha";

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Movimiento
                            {
                                Id = reader.GetInt32(0),
                                Fecha = reader.GetDateTime(1),
                                Monto = reader.GetDecimal(2),
                                Tipo = reader.GetString(3),
                                Descripcion = reader.GetString(4)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public void InsertarMovimiento(Movimiento m)
        {
            const string sql = @"
                INSERT INTO Movimientos (Fecha, Monto, Tipo, Descripcion)
                VALUES (@Fecha, @Monto, @Tipo, @Descripcion);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Fecha", m.Fecha);
                    cmd.Parameters.AddWithValue("@Monto", m.Monto);
                    cmd.Parameters.AddWithValue("@Tipo", m.Tipo);
                    cmd.Parameters.AddWithValue("@Descripcion", m.Descripcion);
                    conn.Open();
                    m.Id = (int)cmd.ExecuteScalar();
                }
            }
        }


        // ── Tasas ──────────────────────────────────────────────────────

        public List<TasaEscalonada> ObtenerTasas()
        {
            var lista = new List<TasaEscalonada>();
            const string sql = "SELECT Mes, TasaAnual FROM TasasEscalonadas ORDER BY Mes";

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new TasaEscalonada
                            {
                                Mes = reader.GetInt32(0),
                                TasaAnual = reader.GetDecimal(1)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        // ── Cálculo via Stored Procedure ───────────────────────────────

        public void EjecutarCalculoSP()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("sp_CalcularIntereses", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ResultadoCalculo> ObtenerResultados()
        {
            var lista = new List<ResultadoCalculo>();
            const string sql = @"
                SELECT Fecha, Dias, SaldoAnterior, TasaAplicada,
                       InteresGenerado, Movimiento, SaldoFinal, Tipo
                FROM   ResultadosCalculo
                ORDER BY Fecha desc, CASE WHEN Tipo = 'MOVIMIENTO' THEN 0 ELSE 1 END";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new ResultadoCalculo
                        {
                            Fecha = r.GetDateTime(0),
                            Dias = r.GetInt32(1),
                            SaldoAnterior = r.GetDecimal(2),
                            TasaAplicada = r.GetDecimal(3),
                            InteresGenerado = r.GetDecimal(4),
                            Movimiento = r.GetDecimal(5),
                            SaldoFinal = r.GetDecimal(6),
                            Tipo = r.GetString(7)
                        });
            }
            return lista;
        }


    }
}