class BasePage:
    def __init__(self, page):
        self.page = page

    def open(self, url):
        self.page.goto(url)

    def wait_for_network_idle(self):
        self.page.wait_for_load_state('networkidle')
