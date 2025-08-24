// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAddFlyTargetingPacket : IMessage<GCAddFlyTargetingPacket>
    {
        private static readonly MessageParser<GCAddFlyTargetingPacket> _parser = new MessageParser<GCAddFlyTargetingPacket>(() => new GCAddFlyTargetingPacket());
        
        public static MessageParser<GCAddFlyTargetingPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAddFlyTargetingPacket() { OnConstruction(); }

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

        public GCAddFlyTargetingPacket Clone() { return new GCAddFlyTargetingPacket(this); }

        public GCAddFlyTargetingPacket(GCAddFlyTargetingPacket other) : this()
        {
            shooter_vid_ = other.shooter_vid_;
            target_vid_ = other.target_vid_;
            x_ = other.x_;
            y_ = other.y_;
        }

        public override bool Equals(object other) { return Equals(other as GCAddFlyTargetingPacket); }
        
        public bool Equals(GCAddFlyTargetingPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAddFlyTargetingPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
