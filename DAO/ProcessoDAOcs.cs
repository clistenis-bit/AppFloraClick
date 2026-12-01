
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using AppFloraClick.Configs;
using AppFloraClick.Models;

namespace AppFloraClick.DAO
{
    public class ProcessoDAO
    {
        // CADASTRAR PROCESSO
        public void Inserir(Processo processo)
        {
            using var con = Conexao.Conectar();
            con.Open();

            const string sql = @"
                INSERT INTO processos
                (numero_pro, data_pro, interessado_pro,
                 assunto_pro, descricao_pro, situacao_pro)
                VALUES
                (@numero, @data, @interessado,
                 @assunto, @descricao, @situacao)";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;

            comando.Parameters.AddWithValue(
                "@numero", processo.Numero);

            comando.Parameters.AddWithValue(
                "@data",
                processo.Data.HasValue
                    ? processo.Data.Value.ToDateTime(TimeOnly.MinValue)
                    : DBNull.Value);

            comando.Parameters.AddWithValue(
                "@interessado", processo.Interessado);

            comando.Parameters.AddWithValue(
                "@assunto", processo.Assunto);

            comando.Parameters.AddWithValue(
                "@descricao",
                (object?)processo.Descricao ?? DBNull.Value);

            comando.Parameters.AddWithValue(
                "@situacao", processo.Situacao);

            comando.ExecuteNonQuery();
        }

        // LISTAR PROCESSOS
        public List<Processo> Listar()
        {
            var lista = new List<Processo>();

            using var con = Conexao.Conectar();
            con.Open();

            const string sql = @"
                SELECT id_pro, numero_pro, data_pro,
                       interessado_pro, assunto_pro,
                       descricao_pro, situacao_pro
                FROM processos";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;

            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(new Processo
                {
                    Id = leitor.GetInt32(
                        leitor.GetOrdinal("id_pro")),

                    Numero = leitor.GetString(
                        leitor.GetOrdinal("numero_pro")),

                    Data = leitor.IsDBNull(
                        leitor.GetOrdinal("data_pro"))
                        ? null
                        : DateOnly.FromDateTime(
                            leitor.GetDateTime(
                                leitor.GetOrdinal("data_pro"))),

                    Interessado = leitor.GetString(
                        leitor.GetOrdinal("interessado_pro")),

                    Assunto = leitor.GetString(
                        leitor.GetOrdinal("assunto_pro")),

                    Descricao = leitor.IsDBNull(
                        leitor.GetOrdinal("descricao_pro"))
                        ? null
                        : leitor.GetString(
                            leitor.GetOrdinal("descricao_pro")),

                    Situacao = leitor.GetString(
                        leitor.GetOrdinal("situacao_pro"))
                });
            }

            return lista;
        }

        // BUSCAR PROCESSO PELO ID
        public Processo? ObterPorId(int id)
        {
            using var con = Conexao.Conectar();
            con.Open();

            const string sql = @"
                SELECT id_pro, numero_pro, data_pro,
                       interessado_pro, assunto_pro,
                       descricao_pro, situacao_pro
                FROM processos
                WHERE id_pro = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;

            comando.Parameters.AddWithValue("@id", id);

            using var leitor = comando.ExecuteReader();

            if (!leitor.Read())
            {
                return null;
            }

            return new Processo
            {
                Id = leitor.GetInt32(
                    leitor.GetOrdinal("id_pro")),

                Numero = leitor.GetString(
                    leitor.GetOrdinal("numero_pro")),

                Data = leitor.IsDBNull(
                    leitor.GetOrdinal("data_pro"))
                    ? null
                    : DateOnly.FromDateTime(
                        leitor.GetDateTime(
                            leitor.GetOrdinal("data_pro"))),

                Interessado = leitor.GetString(
                    leitor.GetOrdinal("interessado_pro")),

                Assunto = leitor.GetString(
                    leitor.GetOrdinal("assunto_pro")),

                Descricao = leitor.IsDBNull(
                    leitor.GetOrdinal("descricao_pro"))
                    ? null
                    : leitor.GetString(
                        leitor.GetOrdinal("descricao_pro")),

                Situacao = leitor.GetString(
                    leitor.GetOrdinal("situacao_pro"))
            };
        }

        // ATUALIZAR PROCESSO
        public void Atualizar(Processo processo)
        {
            using var con = Conexao.Conectar();
            con.Open();

            const string sql = @"
                UPDATE processos
                SET numero_pro = @numero,
                    data_pro = @data,
                    interessado_pro = @interessado,
                    assunto_pro = @assunto,
                    descricao_pro = @descricao,
                    situacao_pro = @situacao
                WHERE id_pro = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;

            comando.Parameters.AddWithValue(
                "@numero", processo.Numero);

            comando.Parameters.AddWithValue(
                "@data",
                processo.Data.HasValue
                    ? processo.Data.Value.ToDateTime(TimeOnly.MinValue)
                    : DBNull.Value);

            comando.Parameters.AddWithValue(
                "@interessado", processo.Interessado);

            comando.Parameters.AddWithValue(
                "@assunto", processo.Assunto);

            comando.Parameters.AddWithValue(
                "@descricao",
                (object?)processo.Descricao ?? DBNull.Value);

            comando.Parameters.AddWithValue(
                "@situacao", processo.Situacao);

            comando.Parameters.AddWithValue(
                "@id", processo.Id);

            comando.ExecuteNonQuery();
        }
    }
}
