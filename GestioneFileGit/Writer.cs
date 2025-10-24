using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestioneFileGit
{
    internal class Writer
    {
        private string filePath;

        public Writer(string path)
        {
            filePath = path;

        }

        public void WriteFile() 
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath)) //stream circoscritto e se lo scrivo sopra  sotto devo fare un close per chiudere lo stream
                {
                    writer.WriteLine("Prima riga");
                    writer.WriteLine("Seconda riga");
                    writer.WriteLine("Terza riga");

                }//si chiude lo stream (canale) tra programma e file

                Console.WriteLine("File scritto con successo");
            }
            catch (Exception ex)
            {
            Console.WriteLine("errore nella scrittura del file "+ ex.Message);

            }



        }

    }
}
