import React, { useState } from 'react';
import { Navbar, Nav, Container, NavDropdown } from 'react-bootstrap';
import { Routes, Route, Link } from 'react-router-dom';

import Home from './Home';
import PartnerAll from './PartnerAll';
import PartnerAdd from './PartnerAdd';

function App() {
    const [show, setShow] = useState(false);
    return (
        <div className="App">
            {/* Main App Navbar */}
            <Navbar bg="dark" variant="dark" expand="lg">
                <Container>
                    <Navbar.Brand as={Link} to="/">React-Bootstrap App</Navbar.Brand>
                    <Navbar.Toggle aria-controls="basic-navbar-nav" />
                    <Navbar.Collapse id="basic-navbar-nav">
                        <Nav className="me-auto">
                            <NavDropdown
                                title="Partners"
                                id="basic-nav-dropdown"
                                show={show}
                                onMouseEnter={() => setShow(true)}
                                onMouseLeave={() => setShow(false)}
                            >
                                <NavDropdown.Item as={Link} to="/partner-all">View All</NavDropdown.Item>
                                <NavDropdown.Item as={Link} to="/partner-add">Add new</NavDropdown.Item>
                            </NavDropdown>
                        </Nav>
                    </Navbar.Collapse>
                </Container>
            </Navbar>

            {/* Main Content */}
            <Routes>
                <Route path="/" element={<Home />} />
                <Route path="/partner-all" element={<PartnerAll />} />
                <Route path="/partner-add" element={<PartnerAdd />} />
            </Routes>
        </div>
    );
}

export default App;