namespace controller

{
    class CultBook
    {
        private static bool usuarioLogado = false;

        static void Main(string[] args)
        {
            MostrarMenu();
        }

        static void MostrarMenu()
        {
            int opcao;
            bool sair = false;

            do
            {
                Console.WriteLine("\n===== MENU CULTBOOK =====");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Cadastrar");
                Console.WriteLine("3. Buscar Livros");
                Console.WriteLine("4. Inserir Livro no Carrinho");
                Console.WriteLine("5. Remover Livro do Carrinho");
                Console.WriteLine("6. Ver Carrinho");
                Console.WriteLine("7. Efetuar Compra");
                Console.WriteLine("8. Sair");
                Console.WriteLine("========================");
                Console.Write("Escolha uma opção: ");

                if (int.TryParse(Console.ReadLine(), out opcao))
                {
                    switch (opcao)
                    {
                        case 1:
                            ExecutarLogin();
                            break;
                        case 2:
                            ExecutarCadastro();
                            break;
                        case 3:
                            ExecutarBuscaLivros();
                            break;
                        case 4:
                            ExecutarInserirCarrinho();
                            break;
                        case 5:
                            ExecutarRemoverCarrinho();
                            break;
                        case 6:
                            ExecutarVerCarrinho();
                            break;
                        case 7:
                            ExecutarEfetuarCompra();
                            break;
                        case 8:
                            sair = true;
                            Console.WriteLine("Saindo da aplicação...");
                            break;
                        default:
                            Console.WriteLine("Opção inválida!");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrada inválida! Digite um número.");
                }
            } while (!sair);
        }

        static void ExecutarLogin()
        {
            if (usuarioLogado)
            {
                Console.WriteLine("\nLogin em construção.");
            }
            
        }

        static void ExecutarCadastro()
        {
            Console.WriteLine("\nCadastrar em construção.");
        }

        static void ExecutarBuscaLivros()
        {
            Console.WriteLine("\nBuscar Livros em construção.");
        }

        static void ExecutarInserirCarrinho()
        {
            Console.WriteLine("\nInserir Livro no Carrinho em construção.");
        }

        static void ExecutarRemoverCarrinho()
        {
            Console.WriteLine("\nRemover Livro do Carrinho em construção.");
        }

        static void ExecutarVerCarrinho()
        {
            Console.WriteLine("\nVer Carrinho em construção.");
        }

        static void ExecutarEfetuarCompra()
        {
            if (usuarioLogado)
            {
                Console.WriteLine("\nEfetuar Compra em construção.");
            }
            else
            {
                Console.WriteLine("\nErro: Você precisa fazer login para efetuar uma compra!");
            }
        }
    }
}