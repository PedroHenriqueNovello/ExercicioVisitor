using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioVisitor
{
    internal class Program
    {

        public interface IVisitor
        {
            void Visitar(Paragrafo paragrafo);
            void Visitar(Tabela tabela);
        }

        // a única função da interface dos elementos dos relatórios é
        // aceitar o visitor
        public interface IElementoRelatorio
        {
            void Aceitar(IVisitor visitor);
        }

        public class Paragrafo : IElementoRelatorio
        {
            public string Texto { get; set; }

            public Paragrafo(string texto)
            {
                Texto = texto;
            }

            public void Aceitar(IVisitor visitor)
            {
                visitor.Visitar(this);
            }
        }

        public class Tabela : IElementoRelatorio
        {
            public List<string> Dados { get; set; }

            public Tabela(List<string> dados)
            {
                Dados = dados;
            }

            public void Aceitar(IVisitor visitor)
            {
                visitor.Visitar(this);
            }
        }

        public class Relatorio
        {
            private List<IElementoRelatorio> _elementos = new List<IElementoRelatorio>();

            public void AdicionarElemento(IElementoRelatorio elemento)
            {
                _elementos.Add(elemento);
            }

            public void Exportar(IVisitor visitor)
            {
                foreach (var elemento in _elementos)
                {
                    elemento.Aceitar(visitor);
                }
            }
        }

        public class ExportadorPDFVisitor : IVisitor
        {
            public void Visitar(Paragrafo paragrafo)
            {
                Console.WriteLine($"[PDF] Desenhando texto com fonte Arial: {paragrafo.Texto}");
            }

            public void Visitar(Tabela tabela)
            {
                
                Console.WriteLine($"[PDF] Desenhando grid da tabela com {tabela.Dados.Count} linhas e renderizando bordas.");
            }
        }

        public class ExportadorHTMLVisitor : IVisitor
        {
            public void Visitar(Paragrafo paragrafo)
            {
                Console.WriteLine($"[HTML] <p>{paragrafo.Texto}</p>");
            }

            public void Visitar(Tabela tabela)
            {
                Console.WriteLine("[HTML] <table>");
                foreach (var dado in tabela.Dados)
                {
                    Console.WriteLine($"[HTML]  <tr><td>{dado}</td></tr>");
                }
                Console.WriteLine("[HTML] </table>");
            }
        }

        public class ExportadorXMLVisitor : IVisitor
        {
            public void Visitar(Paragrafo paragrafo)
            {
               
                Console.WriteLine($"[XML] <paragrafo>{paragrafo.Texto}</paragrafo>");
            }

            public void Visitar(Tabela tabela)
            {
                Console.WriteLine("<tabela>");
                foreach (var linha in tabela.Dados)
                {
                    Console.WriteLine($"  <linha>{linha}</linha>");
                }
                Console.WriteLine("</tabela>");
            }
        }

        public class ExportadorPlanilhaVisitor : IVisitor
        {
            private int _linhaAtual = 1;

            public void Visitar(Paragrafo paragrafo)
            {
                
                Console.WriteLine($"[Planilha] Célula A{_linhaAtual++}: {paragrafo.Texto} (Estilo: Título)");
            }

            public void Visitar(Tabela tabela)
            {
                Console.WriteLine($"[Planilha] Iniciando grid na Linha {_linhaAtual}");
                foreach (var dado in tabela.Dados)
                {
                    Console.WriteLine($"[Planilha] A{_linhaAtual++}: {dado}");
                }
            }
        }

        static void Main(string[] args)
        {
            Relatorio meuRelatorio = new Relatorio();
            meuRelatorio.AdicionarElemento(new Paragrafo("Relatório de Performance"));

            
            meuRelatorio.AdicionarElemento(new Tabela(new List<string> { "Módulo 1: 95%", "Módulo 2: 88%", "Módulo 3: 73%" }));

            //Exportar para XML
            Console.WriteLine("--- Gerando XML ---");
            meuRelatorio.Exportar(new ExportadorXMLVisitor());

            //Exportar Planilha 
            Console.WriteLine("\n--- Gerando Planilha ---");
            meuRelatorio.Exportar(new ExportadorPlanilhaVisitor());

            //Exportar PDF 
            Console.WriteLine("\n--- Gerando PDF ---");
            meuRelatorio.Exportar(new ExportadorPDFVisitor());

            //Exportar HTML
            Console.WriteLine("\n--- Gerando HTML ---");
            meuRelatorio.Exportar(new ExportadorHTMLVisitor());

            Console.ReadLine();
        }
    }
}