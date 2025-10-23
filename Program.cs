using atividade_evento;

Evento evento = new Evento();

evento.cadastrarEvento();

Pessoa p1 = new Pessoa("Luiz", "Rua X", 27);
Pessoa p2 = new Pessoa("Ronald", "Rua Y", 30);
Pessoa p3 = new Pessoa("Maria", "Rua Z", 60);
Pessoa p4 = new Pessoa("Enzo", "Rua I", 7);

System.Console.WriteLine(' ');

evento.registrarPessoa(p1);
evento.registrarPessoa(p2);
evento.registrarPessoa(p3);
evento.registrarPessoa(p4);

System.Console.WriteLine(' ');

evento.imprimirLista();

System.Console.WriteLine(' ');

evento.dados();