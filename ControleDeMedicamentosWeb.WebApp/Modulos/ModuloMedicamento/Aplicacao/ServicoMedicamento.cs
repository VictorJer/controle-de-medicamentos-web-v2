using ControleDeMedicamentosWeb.WebApp.Modulos.ModuloFornecedor.Dominio;
using ControleDeMedicamentosWeb.WebApp.Modulos.ModuloMedicamento.Dominio;
using FluentResults;

namespace ControleDeMedicamentosWeb.WebApp.Modulos.ModuloMedicamento.Aplicacao;

public class ServicoMedicamento
{
    private readonly IRepositorioMedicamento repositorioMedicamento;
    private readonly IRepositorioFornecedor repositorioFornecedor;

    public ServicoMedicamento(
        IRepositorioMedicamento repositorioMedicamento,
        IRepositorioFornecedor repositorioFornecedor)
    {
        this.repositorioMedicamento = repositorioMedicamento;
        this.repositorioFornecedor = repositorioFornecedor;
    }

    public Result Cadastrar(CadastrarMedicamentoDto cadastrarDto)
    {
        if (ExisteMedicamentoComMesmoNome(cadastrarDto.Nome))
            return Falha(nameof(cadastrarDto.Nome), "Já existe um medicamento com o mesmo nome.");

        Fornecedor? fornecedor = repositorioFornecedor.SelecionarPorId(cadastrarDto.IdFornecedor);

        if (fornecedor == null)
            return Falha(nameof(cadastrarDto.IdFornecedor), "Fornecedor não encontrado.");

        Medicamento novoMedicamento = new Medicamento(
            cadastrarDto.Nome,
            cadastrarDto.Descricao,
            fornecedor
        );

        Result resultadoValidacao = ValidarEntidade(novoMedicamento);

        if (resultadoValidacao.IsFailed)
            return resultadoValidacao;

        repositorioMedicamento.Cadastrar(novoMedicamento);

        return Result.Ok();
    }

    public Result Editar(EditarMedicamentoDto editarDto)
    {
        Medicamento? medicamentoSelecionado = repositorioMedicamento.SelecionarPorId(editarDto.Id);

        if (medicamentoSelecionado == null)
            return Result.Fail("Medicamento não encontrado.");

        if (ExisteMedicamentoComMesmoNome(editarDto.Nome, editarDto.Id))
            return Falha(nameof(editarDto.Nome), "Já existe um medicamento com o mesmo nome.");

        Fornecedor? fornecedor = repositorioFornecedor.SelecionarPorId(editarDto.IdFornecedor);

        if (fornecedor == null)
            return Falha(nameof(editarDto.IdFornecedor), "Fornecedor não encontrado.");

        Medicamento medicamentoAtualizado = new Medicamento(
            editarDto.Nome,
            editarDto.Descricao,
            fornecedor
        );

        Result resultadoValidacao = ValidarEntidade(medicamentoAtualizado);

        if (resultadoValidacao.IsFailed)
            return resultadoValidacao;

        bool conseguiuEditar = repositorioMedicamento.Editar(editarDto.Id, medicamentoAtualizado);

        if (!conseguiuEditar)
            return Result.Fail("Medicamento não encontrado.");

        return Result.Ok();
    }

    public Result Excluir(Guid id)
    {
        Medicamento? medicamento = repositorioMedicamento.SelecionarPorId(id);

        if (medicamento == null)
            return Result.Fail("Medicamento não encontrado.");

        repositorioMedicamento.Excluir(id);

        return Result.Ok();
    }

    public List<ListarMedicamentoDto> SelecionarTodos()
    {
        return repositorioMedicamento.SelecionarTodos()
            .Select(m => new ListarMedicamentoDto(
                m.Id,
                m.Nome,
                m.Descricao,
                m.Fornecedor.Id
            )) .ToList();
    }

    public Result<DetalhesMedicamentoDto> SelecionarPorId(Guid id)
    {
        Medicamento? medicamento = repositorioMedicamento.SelecionarPorId(id);

        if (medicamento == null)
            return Result.Fail("Medicamento não encontrado.");

        return Result.Ok(new DetalhesMedicamentoDto(
            medicamento.Id,
            medicamento.Nome,
            medicamento.Descricao,
            medicamento.Fornecedor.Id
        ));
    }

    private bool ExisteMedicamentoComMesmoNome(string nome, Guid? idIgnorado = null)
    {
        return repositorioMedicamento.SelecionarTodos()
            .Any(m =>
                m.Id != idIgnorado &&
                string.Equals(m.Nome, nome, StringComparison.OrdinalIgnoreCase));
    }

    private static Result Falha(string campo, string mensagem)
    {
        return Result.Fail(new Error(mensagem).WithMetadata("Campo", campo));
    }

    private static Result ValidarEntidade(Medicamento medicamento)
    {
        List<string> erros = medicamento.Validar();

        if (erros.Count == 0)
            return Result.Ok();

        return Result.Fail(new Error(erros.First()).WithMetadata("Campo", string.Empty));
    }
}