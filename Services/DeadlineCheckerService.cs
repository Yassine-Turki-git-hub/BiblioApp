using Microsoft.EntityFrameworkCore;
using BiblioApp.Data;
using BiblioApp.Models;

namespace BiblioApp.Services;

/// <summary>
/// Hosted background service that wakes up once per day and sends
/// reminder / overdue emails for active borrowings.
/// </summary>
public class DeadlineCheckerService : BackgroundService
{
    // How often the loop fires (24 hours)
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DeadlineCheckerService> _logger;

    public DeadlineCheckerService(
        IServiceScopeFactory scopeFactory,
        ILogger<DeadlineCheckerService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DeadlineCheckerService started.");

        // Run once immediately on startup, then every 24 h
        while (!stoppingToken.IsCancellationRequested)
        {
            await CheckAndSendEmailsAsync();
            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task CheckAndSendEmailsAsync()
    {
        _logger.LogInformation("Checking borrowing deadlines at {Time}", DateTime.Now);

        // BackgroundService is a singleton; DbContext is scoped → create a scope
        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<BiblioContext>();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        var today = DateTime.Today;

        // ── Active borrowings that have not been returned ─────────
        var activeEmprunts = await context.Emprunts
            .Include(e => e.Livre)
            .Where(e => e.DateRetour == null)
            .ToListAsync();

        foreach (var emprunt in activeEmprunts)
        {
            var daysLeft = (emprunt.DateLimite.Date - today).TotalDays;

            try
            {
                if (daysLeft < 0)
                {
                    // ── Overdue ───────────────────────────────────
                    await emailService.SendEmailAsync(
                        emprunt.EmailEmprunteur,
                        emprunt.NomEmprunteur,
                        "⚠️ Retard de retour — BiblioApp",
                        BuildOverdueEmail(emprunt));

                    _logger.LogInformation(
                        "Overdue email sent to {Email} for livre '{Titre}'.",
                        emprunt.EmailEmprunteur,
                        emprunt.Livre?.Titre);
                }
                else if (daysLeft <= 3)
                {
                    // ── Deadline approaching (≤ 3 days) ──────────
                    await emailService.SendEmailAsync(
                        emprunt.EmailEmprunteur,
                        emprunt.NomEmprunteur,
                        "📅 Rappel de retour — BiblioApp",
                        BuildReminderEmail(emprunt, (int)daysLeft));

                    _logger.LogInformation(
                        "Reminder email sent to {Email} for livre '{Titre}' ({Days} day(s) left).",
                        emprunt.EmailEmprunteur,
                        emprunt.Livre?.Titre,
                        (int)daysLeft);
                }
            }
            catch (Exception ex)
            {
                // Log but continue processing other borrowings
                _logger.LogError(ex,
                    "Failed to send email to {Email} for emprunt {Id}.",
                    emprunt.EmailEmprunteur,
                    emprunt.Id);
            }
        }
    }

    // ── Email templates ───────────────────────────────────────────

    private static string BuildReminderEmail(Emprunt e, int daysLeft)
    {
        string dayWord = daysLeft == 1 ? "jour" : "jours";
        string deadline = e.DateLimite.ToString("dd/MM/yyyy");

        return $"""
        <div style="font-family:Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #ddd;border-radius:8px;overflow:hidden;">
          <div style="background:#1976D2;padding:24px;color:#fff;">
            <h2 style="margin:0;">📅 Rappel de retour de livre</h2>
          </div>
          <div style="padding:24px;">
            <p>Bonjour <strong>{e.NomEmprunteur}</strong>,</p>
            <p>
              Nous vous rappelons que vous avez emprunté le livre
              <strong>« {e.Livre?.Titre ?? "N/A"} »</strong>
              et que la date limite de retour est le
              <strong>{deadline}</strong>
              — soit dans <strong>{daysLeft} {dayWord}</strong>.
            </p>
            <p>Merci de bien vouloir retourner ce livre à temps.</p>
            <hr style="border:none;border-top:1px solid #eee;margin:24px 0;"/>
            <p style="font-size:12px;color:#888;">BiblioApp — Gestion de bibliothèque</p>
          </div>
        </div>
        """;
    }

    private static string BuildOverdueEmail(Emprunt e)
    {
        string deadline = e.DateLimite.ToString("dd/MM/yyyy");
        int daysLate = (int)(DateTime.Today - e.DateLimite.Date).TotalDays;
        string dayWord = daysLate == 1 ? "jour" : "jours";

        return $"""
        <div style="font-family:Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #ddd;border-radius:8px;overflow:hidden;">
          <div style="background:#D32F2F;padding:24px;color:#fff;">
            <h2 style="margin:0;">⚠️ Retard de retour de livre</h2>
          </div>
          <div style="padding:24px;">
            <p>Bonjour <strong>{e.NomEmprunteur}</strong>,</p>
            <p>
              Vous n'avez pas encore retourné le livre
              <strong>« {e.Livre?.Titre ?? "N/A"} »</strong>.
              La date limite était le <strong>{deadline}</strong>
              — soit un retard de <strong>{daysLate} {dayWord}</strong>.
            </p>
            <p>Veuillez retourner ce livre dès que possible.</p>
            <hr style="border:none;border-top:1px solid #eee;margin:24px 0;"/>
            <p style="font-size:12px;color:#888;">BiblioApp — Gestion de bibliothèque</p>
          </div>
        </div>
        """;
    }
}