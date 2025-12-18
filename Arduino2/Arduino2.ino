#include <Servo.h>

//  MY Final project

//  digital pin           functions
//  3                     Door Alarm
//  2                     SOS Alarm
//  4-9                   lights
//  10-11                 Fan
//  12                    door lock


const int relay0 = 3;
const int relay1 = 4;
const int relay2 = 5;  
const int relay3 = 6;  
const int relay4 = 7;  
const int relay5 = 8;  
const int relay6 = 9;
const int relay7 = 10;  
const int relay8 = 11;
const int relay9 = 12;
const int relay10 = 2;
Servo myservo;                  

  
void setup()  
{   

  /*for(int x=1;x<7;x++)
  {
    pinMode("relay"+x, OUTPUT);
    }
   */ 
   
  pinMode(relay0, OUTPUT);
  pinMode(relay1, OUTPUT);
  pinMode(relay2, OUTPUT);
  pinMode(relay3, OUTPUT);
  pinMode(relay4, OUTPUT);
  pinMode(relay5, OUTPUT);
  pinMode(relay6, OUTPUT);
  pinMode(relay7, OUTPUT);
  pinMode(relay8, OUTPUT);
  pinMode(relay9, OUTPUT);
  pinMode(relay10, OUTPUT);

  myservo.attach(12); 
  Serial.begin(9600);    
}  
  
void loop()  
{   
    char receiveVal;
    int pos = 0;     
     
    if(Serial.available() > 0)  
    {          
        receiveVal = Serial.read();  

          //lights relay
       if(receiveVal == 'A')      
          digitalWrite(relay1, 1);      
       else if(receiveVal == 'a')    
          digitalWrite(relay1, 0);
          
       else if(receiveVal == 'B')    
          digitalWrite(relay2, 1);
      else if(receiveVal == 'b')    
          digitalWrite(relay2, 0); 
          
      else if(receiveVal == 'C')    
          digitalWrite(relay3, 1); 
      else if(receiveVal == 'c')    
          digitalWrite(relay3, 0); 
          
      else if(receiveVal == 'D')    
          digitalWrite(relay4, 1); 
      else if(receiveVal == 'd')    
          digitalWrite(relay4, 0); 
          
      else if(receiveVal == 'E')    
          digitalWrite(relay5, 1); 
      else if(receiveVal == 'e')    
          digitalWrite(relay5, 0); 
          
      else if(receiveVal == 'F')    
          digitalWrite(relay6, 1);
      else if(receiveVal == 'f')     
          digitalWrite(relay6, 0);  


       //fan relays

      else if(receiveVal == 'G')    
          digitalWrite(relay7, 1);
      else if(receiveVal == 'g')    
          digitalWrite(relay7, 0); 
          
      else if(receiveVal == 'H')    
          digitalWrite(relay8, 1);
      else if(receiveVal == 'h')    
          digitalWrite(relay8, 0);

      //Door Alarm
      else if (receiveVal == 'I')
           digitalWrite(relay0, 1);
      else if (receiveVal == 'i')
           digitalWrite(relay0, 0);


       //SOS Alarm
       else if (receiveVal == 'J')
       {
        digitalWrite(relay10, 1);        
        }
      else if (receiveVal == 'j')
            digitalWrite(relay10, 0);

        //door lock

      else if (receiveVal == '1'){
        myservo.write(90);              
     delay(15); 
        }
       
      else if (receiveVal == '0'){        
           myservo.write(0);              
      delay(15);
        }  
        else{}
     
    }
        
    delay(50);      
}
