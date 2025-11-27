using System.ComponentModel;

namespace TARGET.MODULOS.Modulos.COMUM.Enums
{
    public enum EnumEndpointPrincipalGateway
    {
        [Description("http://avanade-gateway-api:8080")]
        EndPointGatewayDockerCompose,
        [Description("https://localhost:7046/")]
        EndpointLocalHost
    }
}
