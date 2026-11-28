01_Serialization 
// create serializer 
           
// open file
           
// serialize the object
           
Console.WriteLine("Files saved");
// take file pos to the start of file
           
// deserialize the object

//close the stream

//print

# JSON SER == JsonPropertyName

//create the fs stream object 

// call  static method of JsonSerializer -- fs , list 
           
// fseek to set file position 
           
// de serialize the object call static method -- fs , type 
           
// print 

//close the stream

//print


================================================================================================

##02_Exception_Indexers_Enumerators 





=======================================================================================================
##03_GC_ResourceMgmt --  class MyClass - Finalize() + IDisposable + using block

  

 # main1 
    - create the object of Myclass 
    - call dispose method 
    
        // obj is not referred by any reference.
       // such unreferenced objects are auto garbage collected.
    - GC.collect() 
        // Internally GC is a thread -- that release mem of unreferenced objects
                // GC.Collect() -- increase priority of GC thread.
    -  GC.WaitForPendingFinalizers();
        // If objects are marked for destruction and destructor/Finalize() is
                //  implemented, then wait for execution of all pending Finalize() methods.
	//( dtor => internally become Finalize() method) 
#main2
    // Dispose() with try-catch
   -
===========================================================================================================
04_Interface 



// Using Derived class ref, cannot access default interface method
// Using Derived class ref, can only access overridden methods


// explicit implementation of IA.Fun() 
// will be called on IA ref only - not on Derived ref
 // implicit implemnentation of IA.Fun()


===========================================================================

05_Dynamic 
# main1  
-- // var variables -- static typing -- type is inferred by compiler
        - create var variable num (123)  
   			   // compiler guess type as "int" (based on init)
                           //num = "ABC"; // error: cannot change num type from int to string
 --  // dynamic variables with different types
          - use dynamic create the string (print , use ToLower() , GetType()) 
          - change it to double (string to double) 
              - print it , check type 
 

 -- create the dynamic list 

 -- // dynamic variables with anonymous object 
           - print name , addr  

#main2 
   -  // dynamic dictionary -- ExpandoObject ( new ExpandoObject()) 
         

==================================================================================

06_Reflection 
 -- ways to get the metadata of the class
     
 

