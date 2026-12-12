export interface Layer11Options { visible: boolean; opacity: number; }
export class Layer11 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer11Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
