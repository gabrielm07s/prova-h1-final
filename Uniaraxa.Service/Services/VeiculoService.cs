using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class VeiculoService : IVeiculoService
{
    private readonly IVeiculoRepository _repository;

    public VeiculoService(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<Veiculo> ObterTodos() => _repository.ObterTodos();

    public Veiculo? ObterPorId(int id) => _repository.ObterPorId(id);

    public Veiculo Adicionar(Veiculo veiculo)
    {
        Validar(veiculo, 0);
        veiculo.Id = _repository.Adicionar(veiculo);
        return veiculo;
    }

    public bool Atualizar(int id, Veiculo veiculo)
    {
        if (_repository.ObterPorId(id) is null)
            return false;

        veiculo.Id = id;
        Validar(veiculo, id);
        return _repository.Atualizar(veiculo);
    }

    public bool Excluir(int id) => _repository.Excluir(id);

    public IEnumerable<Veiculo> ObterPorMarca(string marca) => _repository.ObterPorMarca(marca);

    private void Validar(Veiculo veiculo, int idIgnorado)
    {
        if (string.IsNullOrWhiteSpace(veiculo.Placa))
            throw new ArgumentException("A placa é obrigatória.");

        veiculo.Placa = veiculo.Placa.Trim().ToUpperInvariant();

        if (_repository.ExistePlaca(veiculo.Placa, idIgnorado))
            throw new InvalidOperationException("Já existe um veículo com esta placa.");
    }
}
