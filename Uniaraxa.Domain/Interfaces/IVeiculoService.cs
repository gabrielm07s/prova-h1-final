using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IVeiculoService
{
    IEnumerable<Veiculo> ObterTodos();
    Veiculo? ObterPorId(int id);
    Veiculo Adicionar(Veiculo veiculo);
    bool Atualizar(int id, Veiculo veiculo);
    bool Excluir(int id);
    IEnumerable<Veiculo> ObterPorMarca(string marca);
}
