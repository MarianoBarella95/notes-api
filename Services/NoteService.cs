using System.Data.Common;
using System.IO.Compression;
using Microsoft.EntityFrameworkCore;

public class NoteService
{
    private readonly DataContext _context;

    public NoteService(DataContext context)
    {
        _context = context;
    }

    public async Task<List<Note>?> GetNotes()
    {   
        var all = _context.Notes.ToListAsync();

        if (all == null)
        {
            return null;            
        }

        return await all;
    }

    public async Task<Note?> CreateNote(Note note)
    {

        _context.Notes.Add(note);

        await _context.SaveChangesAsync();

        return note;
    }

    public async Task<bool?> UpdateNote(int id, Note updatedNote)
    {   
        var res = _context.Notes.FirstOrDefault(x => x.Id == id);

        if (res == null)
        {
            return false;
        }    

        res.Title = updatedNote.Title;
        res.content = updatedNote.content;

        await _context.SaveChangesAsync();
        
        return true; 
    } 

    public async Task<bool?> DeleteNote(int id)
    {
        var res = _context.Notes.FirstOrDefault(x => x.Id == id);

        if (res == null)
        {
            return false; 
        }

        _context.Notes.Remove(res);

        await _context.SaveChangesAsync();

        return true;
    }
}