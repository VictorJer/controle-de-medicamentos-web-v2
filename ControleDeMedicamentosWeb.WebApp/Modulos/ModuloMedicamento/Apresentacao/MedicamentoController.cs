using AutoMapper;
using ControleDeMedicamentosWeb.WebApp.Compartilhado.Apresentacao.Extensions;
using ControleDeMedicamentosWeb.WebApp.Modulos.ModuloFornecedor.Aplicacao;
using ControleDeMedicamentosWeb.WebApp.Modulos.ModuloMedicamento.Aplicacao;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ControleDeMedicamentosWeb.WebApp.Modulos.ModuloMedicamento.Apresentacao;

public class MedicamentoController(
    ServicoMedicamento servicoMedicamento,
    ServicoFornecedor servicoFornecedor,
    IMapper mapper) : Controller
{
    [HttpGet]
    public ActionResult Listar()
    {
        List<ListarMedicamentoDto> listarDtos = servicoMedicamento.SelecionarTodos();
        List<ListarMedicamentoViewModel> listarVm =
            mapper.Map<List<ListarMedicamentoViewModel>>(listarDtos);

        return View(listarVm);
    }

    [HttpGet]
    public ActionResult Cadastrar()
    {
        CadastrarMedicamentoViewModel cadastrarVm =
            new CadastrarMedicamentoViewModel(string.Empty, string.Empty, Guid.Empty);

        cadastrarVm.Fornecedores = SelecionarFornecedores();

        return View(cadastrarVm);
    }

    [HttpPost]
    public ActionResult Cadastrar(CadastrarMedicamentoViewModel cadastrarVm)
    {
        cadastrarVm.Fornecedores = SelecionarFornecedores();

        if (!ModelState.IsValid)
            return View(cadastrarVm);

        CadastrarMedicamentoDto dto = mapper.Map<CadastrarMedicamentoDto>(cadastrarVm);
        var result = servicoMedicamento.Cadastrar(dto);

        if (result.IsFailed)
        {
            ModelState.AddModelError(result);
            return View(cadastrarVm);
        }

        return RedirectToAction(nameof(Listar));
    }

    [HttpGet]
    public ActionResult Editar(Guid id)
    {
        var result = servicoMedicamento.SelecionarPorId(id);

        if (result.IsFailed)
        {
            TempData.AddErrorMessage(result);
            return RedirectToAction(nameof(Listar));
        }

        EditarMedicamentoViewModel editarVm =
            mapper.Map<EditarMedicamentoViewModel>(result.Value);

        editarVm.Fornecedores = SelecionarFornecedores();

        return View(editarVm);
    }

    [HttpPost]
    public ActionResult Editar(EditarMedicamentoViewModel editarVm)
    {
        editarVm.Fornecedores = SelecionarFornecedores();

        if (!ModelState.IsValid)
            return View(editarVm);

        EditarMedicamentoDto dto = mapper.Map<EditarMedicamentoDto>(editarVm);
        var result = servicoMedicamento.Editar(dto);

        if (result.IsFailed)
        {
            ModelState.AddModelError(result);
            return View(editarVm);
        }

        return RedirectToAction(nameof(Listar));
    }

    [HttpGet]
    public ActionResult Excluir(Guid id)
    {
        var result = servicoMedicamento.SelecionarPorId(id);

        if (result.IsFailed)
        {
            TempData.AddErrorMessage(result);
            return RedirectToAction(nameof(Listar));
        }

        ExcluirMedicamentoViewModel excluirVm =
            mapper.Map<ExcluirMedicamentoViewModel>(result.Value);

        return View(excluirVm);
    }

    [HttpPost]
    public ActionResult Excluir(ExcluirMedicamentoViewModel excluirVm)
    {
        var result = servicoMedicamento.Excluir(excluirVm.Id);

        if (result.IsFailed)
        {
            TempData.AddErrorMessage(result);
            return RedirectToAction(nameof(Listar));
        }

        return RedirectToAction(nameof(Listar));
    }

    private List<SelectListItem> SelecionarFornecedores()
    {
        return servicoFornecedor.SelecionarTodos()
            .Select(f => new SelectListItem(f.Nome, f.Id.ToString()))
            .ToList();
    }
}