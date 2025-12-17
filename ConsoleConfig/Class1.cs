namespace ConsoleConfig
{
    public class ConsoleTitle
    {

        private ConsoleColor originalForegroundColor { get; set; }
        private ConsoleColor currentColor { get; set; }

        public void DisplayTitle()
        {

            this.originalForegroundColor = Console.ForegroundColor;

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(@$"
            
                 /$$$$$$$$ /$$$$$$ /$$   /$$ /$$   /$$  /$$$$$$   /$$$$$$ 
                | $$_____/|_  $$_/| $$$ | $$| $$$ | $$ /$$__  $$ /$$__  $$
                | $$        | $$  | $$$$| $$| $$$$| $$| $$  \ $$| $$  \__/
                | $$$$$     | $$  | $$ $$ $$| $$ $$ $$| $$$$$$$$|  $$$$$$ 
                | $$__/     | $$  | $$  $$$$| $$  $$$$| $$__  $$ \____  $$
                | $$        | $$  | $$\  $$$| $$\  $$$| $$  | $$ /$$  \ $$
                | $$       /$$$$$$| $$ \  $$| $$ \  $$| $$  | $$|  $$$$$$/
                |__/      |______/|__/  \__/|__/  \__/|__/  |__/ \______/                                                                                                                                                                        

            ");
        }

        public void MainMenu()
        {

            bool selected = false;

            string[ ] options = [
                "Nova Receita"
                , "Nova Despesa"
                , "Editar Despesas"
                , "Adicionar Pagamento de despesa"
                , "Relatório de pagamentos"
            ];

            short count = 0;
            int selectedOption = 0;

            while(!selected)
            {
                
                Console.Clear();

                DisplayTitle();

                Console.ForegroundColor = originalForegroundColor;

                foreach(string i in options)
                {   
                    Console.WriteLine(@$"{count}) {(count == selectedOption ? $"[{SelectedOptions(i)}]" : $"{NoSelectedOption(i)}")}");
                    count++;
                }

                count = 0;

                Footer();

                var key = Console.ReadKey(true);

                switch(key.Key) {

                    case ConsoleKey.UpArrow:
                        selectedOption = (selectedOption == 0) ? options.Length - 1 : selectedOption - 1;
                        break;

                    case ConsoleKey.DownArrow:
                        selectedOption = (selectedOption == options.Length - 1) ? 0 : selectedOption + 1;
                        break;

                    case ConsoleKey.Enter:
                        selected = true;
                        break;
                }

            }

         
        }

        public void Footer()
        {
            Console.WriteLine("\n\n\n\n\n\n\n\n====================== Press ESC to exit the program :) ======================");
        }

        private string SelectedOptions(string evt)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            return evt;
        }

        private string NoSelectedOption(string evt)
        {
            Console.ForegroundColor = ConsoleColor.White;
            return evt;
        }

    }
}
