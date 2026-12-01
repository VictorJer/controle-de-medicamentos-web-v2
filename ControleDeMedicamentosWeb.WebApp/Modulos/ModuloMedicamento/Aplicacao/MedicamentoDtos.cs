namespace ControleDeMedicamentosWeb.WebApp.Modulos.ModuloMedicamento.Aplicacao;

public record ListarMedicamentoDto(
    Guid Id,
    string Nome,
    string Descricao,
    Guid IdFornecedor
    // string NomeFornecedor
);

public record CadastrarMedicamentoDto(
    string Nome,
    string Descricao,
    Guid IdFornecedor
);

public record EditarMedicamentoDto(
    Guid Id,
    string Nome,
    string Descricao,
    Guid IdFornecedor
);

public record ExcluirMedicamentoDto(
    Guid Id,
    string Nome,
    string Descricao,
    Guid IdFornecedor
);

public record DetalhesMedicamentoDto(
    Guid Id,
    string Nome,
    string Descricao,
    Guid IdFornecedor
);