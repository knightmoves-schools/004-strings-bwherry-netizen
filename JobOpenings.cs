namespace knightmoves;
public class JobOpenings
{   
    
    public string FirstName = "Bob";

    public string JobTitle = "Software Engineer";

    public string City = "New York";

    public string PrintOpening(){
       string newLine = $@"Dear {FirstName},
       We are excited to inform you about a new job opening for the position of {JobTitle} in {City}. 
       We believe your skills and experience would be a great fit for this role.";




        return newLine;
    }
}
