using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class VeiculoRepository : IVeiculoRepository
{
    private const string Colunas = "Id, Placa, Marca, Modelo, Ano, ValorDiaria, Disponivel";
    private readonly DbContext _context;

    public VeiculoRepository(DbContext context)
    {
        _context = context;
    }

    public IEnumerable<Veiculo> ObterTodos()
    {
        using var conexao = _context.CreateConnection();
        return conexao.Query<Veiculo>($"SELECT {Colunas} FROM Veiculo");
    }

    public Veiculo? ObterPorId(int id)
    {
        using var conexao = _context.CreateConnection();
        return conexao.QueryFirstOrDefault<Veiculo>(
            $"SELECT {Colunas} FROM Veiculo WHERE Id = @Id", new { Id = id });
    }

    public int Adicionar(Veiculo veiculo)
    {
        using var conexao = _context.CreateConnection();
        const string sql = @"
            INSERT INTO Veiculo (Placa, Marca, Modelo, Ano, ValorDiaria, Disponivel)
            VALUES (@Placa, @Marca, @Modelo, @Ano, @ValorDiaria, @Disponivel);
            SELECT last_insert_rowid();";
        return conexao.ExecuteScalar<int>(sql, veiculo);
    }

    public bool Atualizar(Veiculo veiculo)
    {
        using var conexao = _context.CreateConnection();
        const string sql = @"
            UPDATE Veiculo
            SET Placa = @Placa, Marca = @Marca, Modelo = @Modelo, Ano = @Ano,
                ValorDiaria = @ValorDiaria, Disponivel = @Disponivel
            WHERE Id = @Id";
        return conexao.Execute(sql, veiculo) > 0;
    }

    public bool Excluir(int id)
    {
        using var conexao = _context.CreateConnection();
        return conexao.Execute("DELETE FROM Veiculo WHERE Id = @Id", new { Id = id }) > 0;
    }

    public IEnumerable<Veiculo> ObterPorMarca(string marca)
    {
        using var conexao = _context.CreateConnection();
        return conexao.Query<Veiculo>(
            $"SELECT {Colunas} FROM Veiculo WHERE Marca = @Marca COLLATE NOCASE", new { Marca = marca });
    }

    public bool ExistePlaca(string placa, int idIgnorado)
    {
        using var conexao = _context.CreateConnection();
        return conexao.ExecuteScalar<int>(
            "SELECT COUNT(1) FROM Veiculo WHERE Placa = @Placa COLLATE NOCASE AND Id <> @IdIgnorado",
            new { Placa = placa.Trim(), IdIgnorado = idIgnorado }) > 0;
    }
}
