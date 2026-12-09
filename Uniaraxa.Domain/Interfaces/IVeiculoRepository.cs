using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IVeiculoRepository
{
    IEnumerable<Veiculo> ObterTodos();
    Veiculo? ObterPorId(int id);
    int Adicionar(Veiculo veiculo);
    bool Atualizar(Veiculo veiculo);
    bool Excluir(int id);
    IEnumerable<Veiculo> ObterPorMarca(string marca);
    bool ExistePlaca(string placa, int idIgnorado);
}
