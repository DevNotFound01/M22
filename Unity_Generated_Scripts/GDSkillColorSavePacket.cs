// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDSkillColorSavePacket : IMessage<GDSkillColorSavePacket>
    {
        private static readonly MessageParser<GDSkillColorSavePacket> _parser = new MessageParser<GDSkillColorSavePacket>(() => new GDSkillColorSavePacket());
        
        public static MessageParser<GDSkillColorSavePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDSkillColorSavePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint player_id_;
        public uint PlayerId
        {
            get { return player_id_; }
            set { player_id_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<uint> skill_colors_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> SkillColors { get { return skill_colors_; } }

        public GDSkillColorSavePacket Clone() { return new GDSkillColorSavePacket(this); }

        public GDSkillColorSavePacket(GDSkillColorSavePacket other) : this()
        {
            player_id_ = other.player_id_;
            skill_colors_.Add(other.skill_colors_);
        }

        public override bool Equals(object other) { return Equals(other as GDSkillColorSavePacket); }
        
        public bool Equals(GDSkillColorSavePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDSkillColorSavePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
