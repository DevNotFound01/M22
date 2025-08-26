// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCFlyTargetingPacket : IMessage<GCFlyTargetingPacket>
    {
        private static readonly MessageParser<GCFlyTargetingPacket> _parser = new MessageParser<GCFlyTargetingPacket>(() => new GCFlyTargetingPacket());
        
        public static MessageParser<GCFlyTargetingPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCFlyTargetingPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint shooter_vid_;
        public uint ShooterVid
        {
            get { return shooter_vid_; }
            set { shooter_vid_ = value; }
        }

        private uint target_vid_;
        public uint TargetVid
        {
            get { return target_vid_; }
            set { target_vid_ = value; }
        }

        private int x_;
        public int X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private int y_;
        public int Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        public GCFlyTargetingPacket Clone() { return new GCFlyTargetingPacket(this); }

        public GCFlyTargetingPacket(GCFlyTargetingPacket other) : this()
        {
            shooter_vid_ = other.shooter_vid_;
            target_vid_ = other.target_vid_;
            x_ = other.x_;
            y_ = other.y_;
        }

        public override bool Equals(object other) { return Equals(other as GCFlyTargetingPacket); }
        
        public bool Equals(GCFlyTargetingPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCFlyTargetingPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
