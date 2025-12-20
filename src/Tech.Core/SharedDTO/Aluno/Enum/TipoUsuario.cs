using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech.Core.SharedDTO.Aluno.Enum
{
    public enum TipoUsuario
    {
        [Description("Administrador")]
        Administrador,
        [Description("Aluno")]
        Aluno
    }
}
