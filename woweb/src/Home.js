import React from 'react';
import { Container, Button, Alert, Card, Form } from 'react-bootstrap';
import { Link } from 'react-router-dom';

function Home() {
    return (
        <Container className="mt-4">
            <h1>Welcome to My Partner App!</h1>

            <Card style={{ width: '18rem' }} className="mt-3">
                <Card.Body>
                    <Card.Title>All Partners</Card.Title>
                    <Card.Text>
                        <Link to="/partner-all">List of all your partners.</Link>
                    </Card.Text>
                </Card.Body>
            </Card>

        </Container>
    );
}

export default Home;