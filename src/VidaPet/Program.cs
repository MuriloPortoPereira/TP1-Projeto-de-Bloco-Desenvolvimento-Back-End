// animal
string nomeAnimal = "", especie = "", tutor = "", telefone = "";
bool animalCadastrado = false;

// veterinário
string nomeVeterinario = "", crmv = "";
bool veterinarioCadastrado = false;

// consulta
string dataConsulta = "", horarioConsulta = "", situacaoConsulta = "", observacoes = "";
bool consultaExiste = false;

Console.WriteLine("Bem-vindo ao VidaPet!");

int opcao;

do
{
    Console.WriteLine("\n=== Sistema VidaPet ===");
    Console.WriteLine("1 - Cadastrar animal");
    Console.WriteLine("2 - Cadastrar veterinário");
    Console.WriteLine("3 - Agendar consulta");
    Console.WriteLine("4 - Cancelar consulta");
    Console.WriteLine("5 - Consultar agenda");
    Console.WriteLine("6 - Registrar atendimento");
    Console.WriteLine("0 - Encerrar\n");
    Console.Write("Selecione uma opção: ");

    bool opcaoValida = int.TryParse(Console.ReadLine(), out opcao);

    if (!opcaoValida)
    {

        opcao = -1;

    }

    Console.Clear();

    switch (opcao)
    {

        case 1:

            int confirmarNome;
            int opcaoEspecie;
            int confirmarEspecie = 0;
            int confirmarIdade;
            int confirmarTutor;
            int confirmarTelefone;
            int idade = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== Cadastrar animal ===\n");
                Console.Write("Digite o nome do animal: ");

                nomeAnimal = Console.ReadLine() ?? "";

                if (nomeAnimal == "")
                {

                    confirmarNome = 0;
                    Console.WriteLine("\nO nome não pode ficar vazio.");
                    Console.ReadKey();

                }

                else
                {

                    Console.WriteLine($"\nNome informado: {nomeAnimal}");
                    Console.Write("Digite 1 para confirmar ou 0 para corrigir: ");

                    int.TryParse(Console.ReadLine(), out confirmarNome);

                    if (confirmarNome == 0)
                    {

                        Console.WriteLine("\nDigite o nome novamente.");
                        Console.ReadKey();

                    }

                    else if (confirmarNome != 1)
                    {

                        Console.WriteLine("\nOpção inválida.");
                        Console.ReadKey();

                    }
                }

            } while (confirmarNome != 1);

            do
            {
                Console.Clear();
                Console.WriteLine("=== Cadastrar animal ===\n");
                Console.WriteLine("=== Ficha atual ===");
                Console.WriteLine($"Nome: {nomeAnimal}");
                Console.WriteLine("-------------------\n");
                Console.WriteLine("Selecione a espécie:");
                Console.WriteLine("1 - Gato");
                Console.WriteLine("2 - Cachorro");
                Console.Write("\nSelecione uma opção: ");

                int.TryParse(Console.ReadLine(), out opcaoEspecie);

                if (opcaoEspecie == 1)
                {

                    especie = "Gato";

                }

                else if (opcaoEspecie == 2)
                {

                    especie = "Cachorro";

                }

                else
                {

                    especie = "";
                    confirmarEspecie = 0;
                    Console.WriteLine("\nOpção inválida.");
                    Console.ReadKey();

                }

                if (especie != "")
                {

                    Console.WriteLine($"\nEspécie informada: {especie}");
                    Console.Write("Digite 1 para confirmar ou 0 para corrigir: ");

                    int.TryParse(Console.ReadLine(), out confirmarEspecie);

                    if (confirmarEspecie == 0)
                    {

                        Console.WriteLine("\nSelecione a espécie novamente.");
                        Console.ReadKey();

                    }

                    else if (confirmarEspecie != 1)
                    {

                        Console.WriteLine("\nOpção inválida.");
                        Console.ReadKey();

                    }
                }

            } while (confirmarEspecie != 1);

            do
            {
                Console.Clear();
                Console.WriteLine("=== Cadastrar animal ===\n");
                Console.WriteLine("=== Ficha atual ===");
                Console.WriteLine($"Nome: {nomeAnimal}");
                Console.WriteLine($"Espécie: {especie}");
                Console.WriteLine("-------------------\n");
                Console.Write("Digite a idade do animal: ");

                bool idadeValida = int.TryParse(Console.ReadLine(), out idade);

                if (!idadeValida || idade < 0)
                {

                    confirmarIdade = 0;
                    Console.WriteLine("\nIdade inválida.");
                    Console.ReadKey();

                }

                else
                {

                    Console.WriteLine($"\nIdade informada: {idade}");
                    Console.Write("Digite 1 para confirmar ou 0 para corrigir: ");

                    int.TryParse(Console.ReadLine(), out confirmarIdade);

                    if (confirmarIdade == 0)
                    {

                        Console.WriteLine("\nDigite a idade novamente.");
                        Console.ReadKey();

                    }

                    else if (confirmarIdade != 1)
                    {

                        Console.WriteLine("\nOpção inválida.");
                        Console.ReadKey();

                    }
                }

            } while (confirmarIdade != 1);

            do
            {
                Console.Clear();
                Console.WriteLine("=== Cadastrar animal ===\n");
                Console.WriteLine("=== Ficha atual ===");
                Console.WriteLine($"Nome: {nomeAnimal}");
                Console.WriteLine($"Espécie: {especie}");
                Console.WriteLine($"Idade: {idade}");
                Console.WriteLine("-------------------\n");
                Console.Write("Digite o nome do tutor: ");

                tutor = Console.ReadLine() ?? "";

                if (tutor == "")
                {

                    confirmarTutor = 0;
                    Console.WriteLine("\nO nome do tutor não pode ficar vazio.");
                    Console.ReadKey();

                }

                else
                {

                    Console.WriteLine($"\nTutor informado: {tutor}");
                    Console.Write("Digite 1 para confirmar ou 0 para corrigir: ");

                    int.TryParse(Console.ReadLine(), out confirmarTutor);

                    if (confirmarTutor == 0)
                    {

                        Console.WriteLine("\nDigite o tutor novamente.");
                        Console.ReadKey();

                    }

                    else if (confirmarTutor != 1)
                    {

                        Console.WriteLine("\nOpção inválida.");
                        Console.ReadKey();

                    }
                }
            } while (confirmarTutor != 1);

            do
            {
                Console.Clear();
                Console.WriteLine("=== Cadastrar animal ===\n");
                Console.WriteLine("=== Ficha atual ===");
                Console.WriteLine($"Nome: {nomeAnimal}");
                Console.WriteLine($"Espécie: {especie}");
                Console.WriteLine($"Idade: {idade}");
                Console.WriteLine($"Tutor: {tutor}");
                Console.WriteLine("-------------------\n");
                Console.Write("Digite o telefone do tutor: ");

                telefone = Console.ReadLine() ?? "";

                if (telefone == "")
                {

                    confirmarTelefone = 0;
                    Console.WriteLine("\nO telefone não pode ficar vazio.");
                    Console.ReadKey();

                }

                else
                {

                    Console.WriteLine($"\nTelefone informado: {telefone}");
                    Console.Write("Digite 1 para confirmar ou 0 para corrigir: ");

                    int.TryParse(Console.ReadLine(), out confirmarTelefone);

                    if (confirmarTelefone == 0)
                    {

                        Console.WriteLine("\nDigite o telefone novamente.");
                        Console.ReadKey();

                    }

                    else if (confirmarTelefone != 1)
                    {

                        Console.WriteLine("\nOpção inválida.");
                        Console.ReadKey();

                    }
                }

            } while (confirmarTelefone != 1);

            animalCadastrado = true;

            Console.Clear();
            Console.WriteLine("=== Animal cadastrado ===\n");
            Console.WriteLine($"Nome: {nomeAnimal}");
            Console.WriteLine($"Espécie: {especie}");
            Console.WriteLine($"Idade: {idade}");
            Console.WriteLine($"Tutor: {tutor}");
            Console.WriteLine($"Telefone: {telefone}");
            Console.WriteLine("\nCadastro realizado com sucesso!");
            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
            Console.Clear();

            break;

        case 2:

            int confirmarNomeVeterinario;
            int confirmarCrmv;

            do
            {
                Console.Clear();
                Console.WriteLine("=== Cadastrar veterinário ===\n");
                Console.Write("Digite o nome do veterinário: ");

                nomeVeterinario = Console.ReadLine() ?? "";

                if (nomeVeterinario == "")
                {

                    confirmarNomeVeterinario = 0;
                    Console.WriteLine("\nO nome não pode ficar vazio.");
                    Console.ReadKey();

                }

                else
                {

                    Console.WriteLine($"\nNome informado: {nomeVeterinario}");
                    Console.Write("Digite 1 para confirmar ou 0 para corrigir: ");

                    int.TryParse(Console.ReadLine(), out confirmarNomeVeterinario);

                    if (confirmarNomeVeterinario == 0)
                    {

                        Console.WriteLine("\nDigite o nome novamente.");
                        Console.ReadKey();

                    }

                    else if (confirmarNomeVeterinario != 1)
                    {

                        Console.WriteLine("\nOpção inválida.");
                        Console.ReadKey();

                    }
                }
            } while (confirmarNomeVeterinario != 1);

            do
            {
                Console.Clear();
                Console.WriteLine("=== Cadastrar veterinário ===\n");
                Console.WriteLine("=== Ficha atual ===");
                Console.WriteLine($"Nome: {nomeVeterinario}");
                Console.WriteLine("-------------------\n");
                Console.Write("Digite o CRMV: ");

                crmv = Console.ReadLine() ?? "";

                if (crmv == "")
                {

                    confirmarCrmv = 0;
                    Console.WriteLine("\nO CRMV não pode ficar vazio.");
                    Console.ReadKey();

                }

                else
                {

                    Console.WriteLine($"\nCRMV informado: {crmv}");
                    Console.Write("Digite 1 para confirmar ou 0 para corrigir: ");

                    int.TryParse(Console.ReadLine(), out confirmarCrmv);

                    if (confirmarCrmv == 0)
                    {

                        Console.WriteLine("\nDigite o CRMV novamente.");
                        Console.ReadKey();

                    }

                    else if (confirmarCrmv != 1)
                    {

                        Console.WriteLine("\nOpção inválida.");
                        Console.ReadKey();

                    }
                }

            } while (confirmarCrmv != 1);

            veterinarioCadastrado = true;

            Console.Clear();
            Console.WriteLine("=== Veterinário cadastrado ===\n");
            Console.WriteLine($"Nome: {nomeVeterinario}");
            Console.WriteLine($"CRMV: {crmv}");
            Console.WriteLine("\nCadastro realizado com sucesso!");
            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
            Console.Clear();

            break;

        case 3:

            Console.Clear();
            Console.WriteLine("=== Agendar consulta ===\n");

            if (!animalCadastrado || !veterinarioCadastrado)
            {

                Console.WriteLine("Cadastre um animal e um veterinário primeiro.");

            }

            else if (consultaExiste && situacaoConsulta == "Agendada")
            {

                Console.WriteLine("Já existe uma consulta agendada.");

            }

            else
            {

                Console.WriteLine("=== Dados selecionados ===");
                Console.WriteLine($"Animal: {nomeAnimal}");
                Console.WriteLine($"Veterinário: {nomeVeterinario}");
                Console.WriteLine($"CRMV: {crmv}");
                Console.WriteLine("--------------------------\n");
                Console.Write("Digite a data da consulta: ");
                dataConsulta = Console.ReadLine() ?? "";

                Console.WriteLine("\nSelecione o dia da semana:");
                Console.WriteLine("1 - Segunda-feira");
                Console.WriteLine("2 - Terça-feira");
                Console.WriteLine("3 - Quarta-feira");
                Console.WriteLine("4 - Quinta-feira");
                Console.WriteLine("5 - Sexta-feira");
                Console.WriteLine("6 - Sábado");
                Console.WriteLine("7 - Domingo");
                Console.Write("\nDia: ");

                int.TryParse(Console.ReadLine(), out int diaSemana);

                Console.Write("Hora: ");
                int.TryParse(Console.ReadLine(), out int horaConsulta);

                Console.Write("Minutos: ");
                int.TryParse(Console.ReadLine(), out int minutoConsulta);

                int horarioInicial = (horaConsulta * 60) + minutoConsulta;
                int horarioFinal = horarioInicial + 30;

                bool diaValido = diaSemana >= 1 && diaSemana <= 5;

                // 480 = 08:00, 1080 = 18:00 (em minutos)
                bool horarioValido = horaConsulta >= 0 && horaConsulta <= 23 && minutoConsulta >= 0 && minutoConsulta <= 59 && horarioInicial >= 480 && horarioFinal <= 1080;

                if (dataConsulta == "")
                {

                    Console.WriteLine("\nA data é obrigatória.");

                }

                else if (!diaValido)
                {

                    Console.WriteLine("\nA clínica atende de segunda a sexta.");

                }

                else if (!horarioValido)
                {

                    Console.WriteLine("\nHorário inválido.");
                    Console.WriteLine("As consultas acontecem das 08:00 às 18:00.");
                }

                else
                {

                    consultaExiste = true;
                    situacaoConsulta = "Agendada";
                    horarioConsulta = $"{horaConsulta:D2}:{minutoConsulta:D2}";
                    Console.WriteLine("\n=== Consulta agendada ===");
                    Console.WriteLine($"Animal: {nomeAnimal}");
                    Console.WriteLine($"Veterinário: {nomeVeterinario}");
                    Console.WriteLine($"Data: {dataConsulta}");
                    Console.WriteLine($"Horário: {horarioConsulta}");
                    Console.WriteLine($"Situação: {situacaoConsulta}");

                }
            }

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
            Console.Clear();

            break;

        case 4:

            Console.Clear();
            Console.WriteLine("=== Cancelar consulta ===\n");

            if (!consultaExiste)
            {

                Console.WriteLine("Não existe uma consulta cadastrada.");

            }

            else if (situacaoConsulta == "Agendada")
            {

                Console.WriteLine($"Animal: {nomeAnimal}");
                Console.WriteLine($"Veterinário: {nomeVeterinario}");
                Console.WriteLine($"Data: {dataConsulta}");
                Console.WriteLine($"Horário: {horarioConsulta}");
                Console.Write("\nDigite 1 para confirmar o cancelamento: ");

                int.TryParse(Console.ReadLine(), out int confirmarCancelamento);

                if (confirmarCancelamento == 1)
                {

                    situacaoConsulta = "Cancelada";
                    Console.WriteLine("\nConsulta cancelada.");

                }

                else
                {

                    Console.WriteLine("\nCancelamento não realizado.");

                }
            }

            else
            {

                Console.WriteLine($"A consulta está como {situacaoConsulta}.");
                Console.WriteLine("Somente consultas agendadas podem ser canceladas.");

            }

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
            Console.Clear();

            break;

        case 5:

            Console.Clear();
            Console.WriteLine("=== Consultar agenda ===\n");

            if (!consultaExiste)
            {

                Console.WriteLine("Não existe uma consulta cadastrada.");

            }

            else
            {

                Console.WriteLine("=== Consulta encontrada ===");
                Console.WriteLine($"Animal: {nomeAnimal}");
                Console.WriteLine($"Espécie: {especie}");
                Console.WriteLine($"Tutor: {tutor}");
                Console.WriteLine($"Veterinário: {nomeVeterinario}");
                Console.WriteLine($"CRMV: {crmv}");
                Console.WriteLine($"Data: {dataConsulta}");
                Console.WriteLine($"Horário: {horarioConsulta}");
                Console.WriteLine($"Situação: {situacaoConsulta}");

                if (observacoes != "")
                {

                    Console.WriteLine($"Observações: {observacoes}");

                }
            }

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
            Console.Clear();

            break;

        case 6:

            Console.Clear();
            Console.WriteLine("=== Registrar atendimento ===\n");

            if (!consultaExiste)
            {

                Console.WriteLine("Não existe uma consulta cadastrada.");

            }

            else if (situacaoConsulta != "Agendada")
            {

                Console.WriteLine($"A consulta está como {situacaoConsulta}.");
                Console.WriteLine("Somente consultas agendadas podem ser realizadas.");

            }

            else
            {

                Console.Write("Digite o CRMV do veterinário responsável: ");

                string crmvInformado = Console.ReadLine() ?? "";

                if (crmvInformado != crmv)
                {

                    Console.WriteLine("\nSomente o veterinário responsável pode registrar o atendimento.");

                }

                else
                {

                    Console.Write("Digite as observações do atendimento: ");
                    observacoes = Console.ReadLine() ?? "";

                    if (observacoes == "")
                    {

                        Console.WriteLine("\nAs observações não podem ficar vazias.");

                    }

                    else
                    {

                        situacaoConsulta = "Realizada";
                        Console.WriteLine("\nAtendimento registrado.");
                        Console.WriteLine($"Situação: {situacaoConsulta}");
                        Console.WriteLine($"Observações: {observacoes}");

                    }
                }
            }

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
            Console.Clear();

            break;

        case 0:

            Console.WriteLine("Programa encerrado.\n");
            Console.WriteLine("Obrigado por escolher o VidaPet!");

            break;

        default:

            Console.WriteLine("Opção inválida.");
            Console.WriteLine("Pressione qualquer tecla para voltar...");
            Console.ReadKey();
            Console.Clear();

            break;

    }

} while (opcao != 0);
