import math

class Cylinder:
    def __init__(self, radius=1.0, length=1.0):
        self.__radius = radius
        self.__length = length

    def get_radius(self):
        return self.__radius
    
    def set_radius(self, radius):
        self.__radius = radius 
    
    def get_length(self):
        return self.__length
    
    def set_length(self, length):
        self.__length = length

    def area(self):
        return 2 * math.pi * self.__radius * (self.__radius + self.__length)
    
    def volume(self):
        return math.pi * self.__radius ** 2 * self.__length
    
    def cylinderInfo(self):
        print(
            f"Cylinder radius: {self.__radius}, "
            f"length: {self.__length}, "
            f"Area: {self.area():.2f}, "
            f"Volume: {self.volume():.2f}"
        )
