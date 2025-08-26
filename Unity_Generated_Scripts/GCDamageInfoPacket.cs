// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCDamageInfoPacket : IMessage<GCDamageInfoPacket>
    {
        private static readonly MessageParser<GCDamageInfoPacket> _parser = new MessageParser<GCDamageInfoPacket>(() => new GCDamageInfoPacket());
        
        public static MessageParser<GCDamageInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCDamageInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint flag_;
        public uint Flag
        {
            get { return flag_; }
            set { flag_ = value; }
        }

        private int damage_;
        public int Damage
        {
            get { return damage_; }
            set { damage_ = value; }
        }

        private uint target_vid_;
        public uint TargetVid
        {
            get { return target_vid_; }
            set { target_vid_ = value; }
        }

        public GCDamageInfoPacket Clone() { return new GCDamageInfoPacket(this); }

        public GCDamageInfoPacket(GCDamageInfoPacket other) : this()
        {
            vid_ = other.vid_;
            flag_ = other.flag_;
            damage_ = other.damage_;
            target_vid_ = other.target_vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCDamageInfoPacket); }
        
        public bool Equals(GCDamageInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCDamageInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
