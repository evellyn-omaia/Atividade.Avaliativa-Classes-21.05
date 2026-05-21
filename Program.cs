using Aula_20._05_Classes.models;

Pessoa pessoa = new Pessoa();
Aluno aluno = new Aluno();
Diretor diretor = new Diretor();
Professor professor = new Professor();

//=========== ATIVIDADE 2 ================

Funcionario funcionario = new Funcionario();
Gerente gerente = new Gerente();
Desenvolvedor desenvolvedor = new Desenvolvedor();
Estagiario estagiario = new Estagiario();
List<Funcionario> funcionarios = new List<Funcionario>();

//=========== ATIVIDADE  ================

Contas contas = new Contas();
ContaCorrente contaCorrente = new ContaCorrente();
ContaPoupanca contaPoupanca = new ContaPoupanca();

//=========== ATIVIDADE 4 ================


Guerreiro guerreiro = new Guerreiro();
Mago mago = new Mago();
Arqueiro arqueiro = new Arqueiro();

//=========== ATIVIDADE 5  ================


Pedido pedido1 = new PedidoNormal(100);
Pedido pedido2 = new PedidoExpresso(200);
Pedido pedido3 = new PedidoInternacional(300);

//=========== ATIVIDADE  ================

Console.WriteLine("==== Aluno ====");

aluno.Nome = "Evi";
aluno.Idade = 17;
aluno.Nota = 10;

aluno.Apresentar();
Console.WriteLine("");



Console.WriteLine("==== Professor ====");

professor.Nome = "Flexa";
professor.Idade = 30;
professor.Salario = 10000;

professor.Apresentar();
Console.WriteLine("");

Console.WriteLine("==== Diretor ====");

diretor.Nome = "Joana";
diretor.Idade = 19;
diretor.Salario = 3000;

diretor.Apresentar();
Console.WriteLine("");

Console.WriteLine("----- ATV 2 -----");


Console.WriteLine("==== Gerente ====");

gerente.Nome = "Evellyn";
gerente.Salario = 10000;

Console.WriteLine("==== Desenvolvedor ====");

desenvolvedor.Nome = "João";
desenvolvedor.Salario = 12000;


Console.WriteLine("==== Estagiario ====");

estagiario.Nome = "Marta";
estagiario.Salario = 700;


funcionarios.Add(gerente);
funcionarios.Add(desenvolvedor);
funcionarios.Add(estagiario);


for (int i = 0; i < funcionarios.Count; i++)
{
    funcionarios[i].Apresentar();
    Console.WriteLine("");
}

Console.WriteLine("");

Console.WriteLine("----- ATV 3 -----");


contaCorrente.Taxa = 3;
Console.WriteLine("");
Console.WriteLine("");
bool estado = true;

while (estado)
{
 

    Console.WriteLine("");
    Console.WriteLine("=================================");
    Console.WriteLine("        SISTEMA BANCÁRIO         ");
    Console.WriteLine("=================================");
    Console.WriteLine("");

    Console.WriteLine("1 - Criar Conta Corrente");
    Console.WriteLine("2 - Criar Conta Poupança");
    Console.WriteLine("3 - Depositar");
    Console.WriteLine("4 - Sacar");
    Console.WriteLine("5 - Mostrar Rendimento");
    Console.WriteLine("6 - Mostrar Dados");
    Console.WriteLine("7 - Sair");

    Console.WriteLine("");
    Console.Write("Escolha uma opção: ");
    Console.Write("Opção: ");
    int opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:

            Console.WriteLine("");
            Console.WriteLine("//// CONTA CORRENTE ////");

            Console.Write("Número: ");
            contaCorrente.Numero = int.Parse(Console.ReadLine());
            Console.WriteLine("");
            Console.Write("Titular: ");
            contaCorrente.Titular = Console.ReadLine();
            Console.WriteLine("");
            Console.Write("Saldo Inicial: ");
            double valorDepositar = double.Parse(Console.ReadLine());

            contaCorrente.Depositar(valorDepositar);

            Console.WriteLine("");
            Console.WriteLine("Conta corrente criada!");

            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("Deseja visualizar seus dados salvos?");
            Console.WriteLine("");
            Console.WriteLine("1 - SIM  /  2 - NÃO");
            Console.WriteLine("");
            int opcao2 = int.Parse(Console.ReadLine());

            if (opcao2 == 1)
            {
                contaCorrente.ExibirSaldo();
            }
            if (opcao2 == 2)
            {
                break;
            }
            break;

        case 2:

            Console.WriteLine("");
            Console.WriteLine("//// CONTA POUPANÇA ////");

            Console.Write("Número: ");
            contaPoupanca.Numero = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");
            Console.Write("Titular: ");
            contaPoupanca.Titular = Console.ReadLine();
            Console.WriteLine("");
            Console.Write("Saldo Inicial: ");
            valorDepositar = double.Parse(Console.ReadLine());

            contaPoupanca.Depositar(valorDepositar);

            Console.WriteLine("");
            Console.WriteLine("Conta poupança criada!");

            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("Deseja visualizar seus dados salvos?");
            Console.WriteLine("");
            Console.WriteLine("1 - SIM  /  2 - NÃO");
            Console.WriteLine("");
            opcao2 = int.Parse(Console.ReadLine());

            if (opcao2 == 1)
            {
                contaPoupanca.ExibirSaldo();
            }
            if (opcao2 == 2)
            {
                break;
            }

            break;

        case 3:

            Console.WriteLine("");
            Console.WriteLine("1 - Conta Corrente");
            Console.WriteLine("2 - Conta Poupança");

            Console.Write("");
            Console.Write("Escolha a conta: ");

            int contaDeposito = int.Parse(Console.ReadLine());
            Console.WriteLine("");
            Console.Write("Valor do depósito: ");
            valorDepositar = double.Parse(Console.ReadLine());
            Console.WriteLine("");
            if (contaDeposito == 1)
            {
                contaCorrente.Depositar(valorDepositar);

                Console.WriteLine("Deposito Concluido!!");

                Console.WriteLine("");
                Console.WriteLine("");

                Console.WriteLine("Deseja visualizar seus dados salvos?");
                Console.WriteLine("");
                Console.WriteLine("1 - SIM  /  2 - NÃO");

                opcao2 = int.Parse(Console.ReadLine());
                Console.WriteLine("");
                if (opcao2 == 1)
                {
                    contaCorrente.ExibirSaldo();
                }
                if (opcao2 == 2)
                {
                    break;
                }
            }
            else
            {
                contaPoupanca.Depositar(valorDepositar);
                Console.WriteLine("");
                Console.WriteLine("");

                Console.WriteLine("Deseja visualizar seus dados salvos?");
                Console.WriteLine("");
                Console.WriteLine("1 - SIM  /  2 - NÃO");

                opcao2 = int.Parse(Console.ReadLine());
                Console.WriteLine("");
                if (opcao2 == 1)
                {
                    contaPoupanca.ExibirSaldo();
                }
                if (opcao2 == 2)
                {
                    break;
                }
            }

            break;

        case 4:

            Console.WriteLine("");
            Console.WriteLine("1 - Conta Corrente");
            Console.WriteLine("2 - Conta Poupança");

            Console.Write("");
            Console.Write("Escolha a conta: ");

            int contaSaque = int.Parse(Console.ReadLine());
            Console.WriteLine("");
            Console.Write("Valor do saque: ");
            double valorSacar = double.Parse(Console.ReadLine());
            Console.WriteLine("");
            if (contaSaque == 1)
            {
                contaCorrente.Sacar(valorSacar);
            }
            else
            {
                contaPoupanca.Sacar(valorSacar);
            }

            break;

        case 5:

            Console.WriteLine("");

            contaPoupanca.MostrarRendimentos();

            break;

        case 6:

            Console.WriteLine("");
            Console.WriteLine("1 - Conta Corrente");
            Console.WriteLine("2 - Conta Poupança");

            Console.Write("");
            Console.Write("Escolha a conta: ");

            int mostrar = int.Parse(Console.ReadLine());
            Console.WriteLine("");
            if (mostrar == 1)
            {
                contaCorrente.ExibirSaldo();
            }
            else
            {
                contaPoupanca.ExibirSaldo();
            }

            break;

        case 7:

            Console.WriteLine("");
            Console.WriteLine("Encerrando sistema...");
            estado = false;
            break;

        default:

            Console.WriteLine("");
            Console.WriteLine("Opção inválida!");
            break;
    }

}

Console.WriteLine("");

Console.WriteLine("----- ATV 4 -----");

Console.WriteLine("");

bool estado2 = true;



while (estado2)
{


    Console.WriteLine("");
    Console.WriteLine("================================");
    Console.WriteLine("        SISTEMA RPG             ");
    Console.WriteLine("================================");

    Console.WriteLine("");
    Console.WriteLine("1 - Criar Guerreiro");
    Console.WriteLine("2 - Criar Mago");
    Console.WriteLine("3 - Criar Arqueiro");
    Console.WriteLine("4 - Atacar");
    Console.WriteLine("5 - Mostrar Status");
    Console.WriteLine("6 - Tomar Dano");
    Console.WriteLine("7 - Sair");

    Console.WriteLine("");
    Console.Write("Escolha uma opção: ");

    int opcao3 = int.Parse(Console.ReadLine());



    switch (opcao3)
    {
        case 1:

            Console.WriteLine("");
            Console.WriteLine("//// GUERREIRO ////");
            Console.WriteLine("");
            Console.Write("Nome: ");
            guerreiro.Nome = Console.ReadLine();
            Console.WriteLine("");
            Console.Write("Vida: ");
            guerreiro.Vida = int.Parse(Console.ReadLine());

            Console.WriteLine("");
            Console.WriteLine("Guerreiro criado!");

            break;

        case 2:

            Console.WriteLine("");
            Console.WriteLine("//// MAGO ////");
            Console.WriteLine("");
            Console.Write("Nome: ");
            mago.Nome = Console.ReadLine();
            Console.WriteLine("");
            Console.Write("Vida: ");
            mago.Vida = int.Parse(Console.ReadLine());

            Console.WriteLine("");
            Console.WriteLine("Mago criado!");

            break;

        case 3:

            Console.WriteLine("");
            Console.WriteLine("//// ARQUEIRO ////");
            Console.WriteLine("");
            Console.Write("Nome: ");
            arqueiro.Nome = Console.ReadLine();
            Console.WriteLine("");
            Console.Write("Vida: ");
            arqueiro.Vida = int.Parse(Console.ReadLine());

            Console.WriteLine("");
            Console.WriteLine("Arqueiro criado!");

            break;

        case 4:

            Console.WriteLine("");
            Console.WriteLine("1 - Guerreiro");
            Console.WriteLine("2 - Mago");
            Console.WriteLine("3 - Arqueiro");

            Console.Write("");
            Console.Write("Escolha quem vai atacar: ");

            int ataque = int.Parse(Console.ReadLine());
            Console.WriteLine("");
            if (ataque == 1)
            {
                guerreiro.Atacar();
            }
            else if (ataque == 2)
            {
                mago.Atacar();
            }
            else
            {
                arqueiro.Atacar();
            }

            break;

        case 5:

            Console.WriteLine("");
            Console.WriteLine("1 - Guerreiro");
            Console.WriteLine("2 - Mago");
            Console.WriteLine("3 - Arqueiro");

            Console.Write("");
            Console.Write("Escolha o personagem: ");

            int status = int.Parse(Console.ReadLine());

            if (status == 1)
            {
                guerreiro.MostrarStatus();
            }
            else if (status == 2)
            {
                mago.MostrarStatus();
            }
            else
            {
                arqueiro.MostrarStatus();
            }

            break;

        case 6:

            Console.WriteLine("");
            Console.WriteLine("1 - Guerreiro");
            Console.WriteLine("2 - Mago");
            Console.WriteLine("3 - Arqueiro");

            Console.Write("");
            Console.Write("Quem vai tomar dano? ");

            int personagem = int.Parse(Console.ReadLine());
            Console.WriteLine("");
            Console.Write("Quantidade de dano: ");
            int dano = int.Parse(Console.ReadLine());

            if (personagem == 1)
            {
                guerreiro.Vida -= dano;
            }
            else if (personagem == 2)
            {
                mago.Vida -= dano;
            }
            else
            {
                arqueiro.Vida -= dano;
            }

            Console.WriteLine("");
            Console.WriteLine("Dano aplicado!");

            break;

        case 7:

            Console.WriteLine("");
            Console.WriteLine("Saindo do jogo...");
            estado2 = false;
            break;

        default:

            Console.WriteLine("");
            Console.WriteLine("Opção inválida!");
            break;
    }

}

Console.WriteLine("----- ATV 3 -----");



Console.WriteLine("Pedido Normal");
Console.WriteLine("Valor: R$" + pedido1.ValorTotal);
Console.WriteLine("Entrega: R$" + pedido1.CalcularEntrega());

Console.WriteLine();

Console.WriteLine("Pedido Expresso");
Console.WriteLine("Valor: R$" + pedido2.ValorTotal);
Console.WriteLine("Entrega: R$" + pedido2.CalcularEntrega());

Console.WriteLine();

Console.WriteLine("Pedido Internacional");
Console.WriteLine("Valor: R$" + pedido3.ValorTotal);
Console.WriteLine("Entrega: R$" + pedido3.CalcularEntrega());
