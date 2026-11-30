using System;

namespace TestNotationPolonaise
{
    class Program
    {
        /// <summary>
        /// Donne le résultat d'une formule écrite en notation polonaise
        /// </summary>
        /// <param name="formule">formul en notation polonaise</param>
        /// <returns>résultat</returns>
        static double Polonaise(String formule)
        {
            try
            {
                // transformation d'une formule en vecteur
                string[] vec = formule.Split(' ');

                // nombre de cases dans le vecteur
                int nbCases = vec.Length;

                // boucler tant que le nombre de cases est supérieur à 1
                while (nbCases > 1)
                {
                    // recherche d'un signe en partant de la fin du vecteur
                    int k = nbCases - 1;
                    while (k > 0 && vec[k] != "+" && vec[k] != "-" && vec[k] != "*" && vec[k] != "/")
                    {
                        k--;
                    }

                    // récupération des 2 valeurs situées à la droite du signe
                    float val1 = float.Parse(vec[k + 1]);
                    float val2 = float.Parse(vec[k + 2]);

                    // calcul
                    float result = 0;
                    switch (vec[k])
                    {
                        case "+": result = val1 + val2; break;
                        case "-": result = val1 - val2; break;
                        case "*": result = val1 * val2; break;
                        case "/":

                            if (val2 == 0)
                            {
                                return Double.NaN;
                            }
                            result = val1 / val2; break;

                    }

                    // stockage du résultat
                    vec[k] = result.ToString();

                    // décalage des 2 cellules suivantes 
                    for (int j = k + 1; j < nbCases - 2; j++)
                    {
                        vec[j] = vec[j + 2];
                    }

                    // les cases suivantes sont remplacées par des espaces
                    for (int j = nbCases - 2; j < nbCases; j++)
                    {
                        vec[j] = " ";
                    }
                    nbCases = nbCases - 2;
                }

                // renvoyer le résultat
                return Double.Parse(vec[0]);
            }
            catch
            {
                // erreur rencontrée 
                return Double.NaN;
            }
        }
            
        /// <summary>
        /// saisie d'une réponse d'un caractère parmi 2
        /// </summary>
        /// <param name="message">message à afficher</param>
        /// <param name="carac1">premier caractère possible</param>
        /// <param name="carac2">second caractère possible</param>
        /// <returns>caractère saisi</returns>
        static char saisie(string message, char carac1, char carac2)
        {
            char reponse;
            do
            {
                Console.WriteLine();
                Console.Write(message + " (" + carac1 + "/" + carac2 + ") ");
                reponse = Console.ReadKey().KeyChar;
            } while (reponse != carac1 && reponse != carac2);
            return reponse;
        }

        /// <summary>
        /// Saisie de formules en notation polonaise pour tester la fonction de calul
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            // déclaration
            char reponse;

            // boucle sur la saisie de formules
            do
            {
                Console.WriteLine();
                Console.WriteLine("entrez une formule polonaise en séparant chaque partie par un espace : ");
                string laFormule = Console.ReadLine();

                // affichage du résultat
                Console.WriteLine("Résultat =  " + Polonaise(laFormule));

                // continuer ou pas à entrer un fomule polonaise
                reponse = saisie("Voulez-vous continuer ?", 'O', 'N');
            } while (reponse == 'O');
        }
    }
}