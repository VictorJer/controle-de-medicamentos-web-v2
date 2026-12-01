using AutoMapper;
using ControleDeMedicamentosWeb.WebApp.Modulos.ModuloMedicamento.Aplicacao;

namespace ControleDeMedicamentosWeb.WebApp.Modulos.ModuloMedicamento.Apresentacao;

public class MedicamentoProfile : Profile
{
    public MedicamentoProfile()
    {
        CreateMap<ListarMedicamentoDto, ListarMedicamentoViewModel>();
        CreateMap<CadastrarMedicamentoViewModel, CadastrarMedicamentoDto>();
        CreateMap<EditarMedicamentoViewModel, EditarMedicamentoDto>();
        CreateMap<DetalhesMedicamentoDto, EditarMedicamentoViewModel>();
        CreateMap<DetalhesMedicamentoDto, ExcluirMedicamentoViewModel>();
    }
}