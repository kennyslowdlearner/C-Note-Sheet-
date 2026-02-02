import random

fruits = {3, 4.5555, "7"}
number = 21

mnumber = complex(number)
x, y, z = fruits
story = "Miming"
story1 = "is a cutie cat"


xy = str(x)
yy = complex(y)
zy = int (z)

print(type(mnumber)) #determine the type of variable
print(xy, yy, zy)

for a in (story): #use for loop to print each letter of the string
    print(a)

print(len(story))

#for in and not in if-else statement
if "cutie" in story:
    print ("meow meow is cutie")
elif "anger" not in story:
    print("meow meow is not anger")

print (story[-7:]) #uses the string slicing to print the last 7 letters of the string

print(story.upper()) #print the string in uppercase
print(story.lower()) #print the string in lowercase
print(story.strip()) #print the string without any leading or trailing spaces
print(story.replace("Miming", "Kopi")) #replace a part of the string with another string
print(story.split()) #split the string into a list
print(story + " " + story1) #concatenate two strings

#f string
newText = f"{story}'s age is {number:.2f}\n"
print(newText)
nfloat = float(number)
print(f"{story}'s age is {number}\n")


print('story \'Meow\' in disguise\n')
print('story \'Meow\' in disguise\r')
print('story \'Meow\' in disguise\b')


print(random.randrange(1,999))

a = 200;
print(isinstance(a, int)) #check if the variable is of a certain type, returns true or false

print(10%2) #modulus operator, returns the remainder of the division
print(2**3) #exponentiation operator, returns the power of a number
print(17//2) #floor division operator, returns the integer part of the division
a &= 3
print(a) #bitwise AND operator, returns the binary AND of two numbers

a |= 3
print(a) #bitwise OR operator, returns the binary OR of two numbers

a ^= 3
print(a) #bitwise XOR operator, returns the binary XOR of two numbers

a >>= 3
print(a) #bitwise right shift operator, shifts the bits of a number to the right

a <<= 3
print(a) #bitwise left shift operator, shifts the bits of a number to the left

'''a := 3
print(a) #assignment operator, assigns a value to a variable'''
