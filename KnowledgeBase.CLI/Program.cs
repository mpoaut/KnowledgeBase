
using KnowledgeBase.CLI.Cli;
using KnowledgeBase.CLI.Services;

var knowledgeService = new KnowledgeService();
var app = new ConsoleApp(knowledgeService);
app.Run();
