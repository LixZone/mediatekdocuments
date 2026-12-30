using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaTekDocuments.model
{
    /// <summary>
    /// Classe représentant un utilisateur de l'application
    /// </summary>
    public class Utilisateur
    {
        /// <summary>
        /// Id de l'utilisateur
        /// </summary>
        public int Id { get; set; }        
        
        /// <summary>
        /// Login de l'utilisateur
        /// </summary>
        public string Login { get; set; }

        /// <summary>
        /// Mot de passe de l'utilisateur
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Id du service auquel appartient l'utilisateur
        /// </summary>
        public string IdService { get; set; }

        /// <summary>
        /// Libellé du service (renseigné après récupération)
        /// </summary>
        public string Service { get; set; }

        /// <summary>
        /// Constructeur
        /// </summary>
        public Utilisateur(int id, string login, string password, string idService, string service)
        {
            Id = id;
            Login = login;
            Password = password;
            IdService = idService;
            Service = service;
        }
    }
}
