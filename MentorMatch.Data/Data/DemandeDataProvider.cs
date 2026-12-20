using MentorMatch.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MentorMatch.Data.Data
{
    public class DemandeDataProvider : IDemandeDataProvider
    {
        private readonly MentorMatchDbContext _context;

        public DemandeDataProvider(MentorMatchDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retourne la liste des demandes avec leur mentor,
        /// de la date de fin la plus proche à la plus éloignée.
        /// </summary>
        public List<DemandeMentorat> GetToutesDemandesAvecMentors()
        {
            return _context.DemandesMentorat
                .Include(d => d.EtudiantMentor)
                .OrderBy(d => d.DateFin)
                .ToList();
        }

        public DemandeMentorat? GetDemandeParId(int id)
        {
            return _context.DemandesMentorat
                .Include(d => d.EtudiantMentor)
                .FirstOrDefault(d => d.Id == id);
        }

        public void AjouterDemande(DemandeMentorat demande)
        {
            // Compléter
            _context.DemandesMentorat.Add(demande);
            _context.SaveChanges();
        }

        /// <summary>
        /// Modifie une demande. Si la demande n'existe pas ou si elle est assignée à un mentor, on ne fait rien.
        /// </summary>
        /// <param name="demande">La demande contenant les nouvelles valeurs (et l'identifiant de la demande à modifier)</param>
        public void ModifierDemande(DemandeMentorat demande)
        {
            // Compléter
            //  - Une demande assignée à un mentor ne peut pas être modifiée.

            DemandeMentorat? demandeExistante = _context.DemandesMentorat.Find(demande.Id);

            if (demandeExistante != null && demandeExistante.EtudiantMentorId == null)
            {
                // Mettre à jour les propriétés de la demande existante avec les nouvelles valeurs
                demandeExistante.NumeroEtudiant = demande.NumeroEtudiant;
                demandeExistante.Titre = demande.Titre;
                demandeExistante.Description = demande.Description;
                demandeExistante.Domaine = demande.Domaine;
                demandeExistante.DateFin = demande.DateFin;
                _context.SaveChanges();
            }
            else
            {
                
            }
        }

        public void SupprimerDemande(int id)
        {
            DemandeMentorat? demande = _context.DemandesMentorat.Find(id);
            if (demande != null)
            {
                _context.DemandesMentorat.Remove(demande);
                _context.SaveChanges();
            }
        }

        public void AssignerMentor(int demandeId, int mentorId)
        {
            DemandeMentorat? demande = _context.DemandesMentorat.Find(demandeId);

            if (demande != null)
            {
                // Lier avec l'identifiant : le mentor existe déjà dans la base de données
                demande.EtudiantMentorId = mentorId;
                _context.SaveChanges();
            }
        }

        public void RetirerMentor(int demandeId)
        {
            // Compléter
            DemandeMentorat? demande = _context.DemandesMentorat.Find(demandeId);
            if (demande != null)
            {
                // On vide seulement la clé étrangère, car le mentor reste dans la base de données
                demande.EtudiantMentorId = null;
                _context.SaveChanges();
            }
        }

        public int GetNombreDemandesEnCours()
        {
            DateOnly aujourdhui = DateOnly.FromDateTime(DateTime.Now);

            return _context.DemandesMentorat
                .Count(d => aujourdhui <= d.DateFin && d.EtudiantMentorId != null);
        }

        public int GetNombreDemandesEnAttente()
        {
            DateOnly aujourdhui = DateOnly.FromDateTime(DateTime.Now);

            // Retirer return 0; et compléter
            return _context.DemandesMentorat.Count(d => aujourdhui <= d.DateFin && d.EtudiantMentorId == null);
        }
    }
}
