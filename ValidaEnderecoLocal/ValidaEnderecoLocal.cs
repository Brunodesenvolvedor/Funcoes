using System;
using System.Collections.Generic;
using System.Text;

// agora preciso aprender a usar enum para diferenciar os tipos de erros, com isso, posso resolver a questão do método que faz a validação não emitir mensagens de erro.

namespace Carto.Core
{
    public static class ValidaEnderecoLocal
    {
        public static bool ValidarEndereco(string endereco)
        {
            bool naoVazio = EnderecoNaoVazio(endereco);

            if (naoVazio == false)
            {
                return false;
                Console.WriteLine("O endereço precisa ser absoluto (ex: C:\\pasta\\arquivo.cs) e não relativo (ex: .\\arquivo.cs).");
            }
            else
            {
                bool absoluto = EnderecoAbsoluto(endereco);
                if (absoluto == true)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        private static bool EnderecoNaoVazio(string endereco)
        {
            if (string.IsNullOrWhiteSpace(endereco))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private static bool CaracteresValidos(string endereco)
        {
            // Separa o endereço em dois: o caminho da pasta e o nome do arquivo, pois o GetInvalidPathChars não pega * e ? mesmo eles sendo proibidos em nomes de pastas e arquivos. 
            string pasta = Path.GetDirectoryName(endereco);
            string arquivo = Path.GetFileName(endereco);

            // GetInvalid... retorna um array de char com os caracteres inválidos para pastas/caminhos
            char[] invalidosPasta = Path.GetInvalidPathChars();

            // GetInvalidFile... retorna um array de char com os caracteres inválidos para nomes de arquivos
            char[] invalidosArquivo = Path.GetInvalidFileNameChars();

            // lambda: um foreach que percorre os caracteres (c, um char) de 'pasta' e verifica se ele estão em 'invalidosPasta'
            bool pastaInvalida = pasta.Any(c => invalidosPasta.Contains(c));

            // lambda: percorre os caracteres (c, um char) de 'arquivo' e verifica se eles estão em 'invalidosArquivo'
            bool arquivoInvalido = arquivo.Any(c => invalidosArquivo.Contains(c));

            // Retorna true se pelo menos um dos dois (pasta ou arquivo) tiver caractere inválido
            return pastaInvalida || arquivoInvalido;
        }

        private static bool EnderecoAbsoluto(string endereco)
        {
            // IsPathRooted retorna true se for absoluto (ex: "C:\Pasta\arquivo.txt")
            return Path.IsPathRooted(endereco);
        }
    }
}
