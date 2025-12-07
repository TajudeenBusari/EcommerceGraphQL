// MongoDB Initialization Script for Product Service
print('=====Starting MongoDB initialization for Ecommerce Microservices=====');

//switch to productdb

db=db.getSiblingDB('productdb');
print("Creating Productdb database and user...");

// Create user for productdb with readWrite role
db.createUser({
  user: 'productUser',
  pwd: 'productPass123',
  roles: [{ role: 'readWrite', db: 'productdb' }],
});
print("User productUser created successfully.");

db.createCollection('products');

print("Databases:");
db.getSiblingDB("admin")
    .adminCommand({ listDatabases: 1 })
    .databases.forEach(function(d) {
    print(" - " + d.name);
});